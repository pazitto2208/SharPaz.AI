import { createContext, type ReactNode, useContext, useEffect, useState } from "react"
import { useNotificationContext } from "../Notification/NotificationContext"
import { useLocalizationContext } from "../Localization/LocalizationContext"
import {
    AIAgentOpenApiToolArraySchema,
    AIAgentOpenApiToolSchema,
    type AIAgentOpenApiToolModel,
} from "../../Schemas/AIAgent/AIAgentOpenApiToolSchema"

interface IAIAgentOpenApiToolsContextProps {
    loading: boolean
    tools: AIAgentOpenApiToolModel[]
    getAll: () => Promise<void>
    create: (tool: AIAgentOpenApiToolModel) => Promise<void>
    update: (tool: AIAgentOpenApiToolModel) => Promise<void>
    remove: (id: string) => Promise<void>
}

export const AIAgentOpenApiToolsContext = createContext<IAIAgentOpenApiToolsContextProps | undefined>(undefined)

interface IAIAgentOpenApiToolsProviderProps {
    agentName: string
    children: ReactNode
}

export const AIAgentOpenApiToolsProvider = ({ agentName, children }: IAIAgentOpenApiToolsProviderProps) => {
    const BASE_URL = import.meta.env.VITE_API_AI_AGENTS_URL
    const API_KEY = import.meta.env.VITE_API_AI_AGENTS_KEY
    const [loading, setLoading] = useState(false)
    const [tools, setTools] = useState<AIAgentOpenApiToolModel[]>([])
    const notificationContext = useNotificationContext()
    const localizationContext = useLocalizationContext()

    useEffect(() => {
        void getAll()
    }, [agentName])

    function getUrl(id?: string) {
        const path = `${BASE_URL}/${encodeURIComponent(agentName)}/tools/openapi`
        return new URL(id ? `${path}/${encodeURIComponent(id)}` : path)
    }

    function createHeaders(json = false) {
        const headers = new Headers()
        headers.set("x-api-key", API_KEY)
        if (json) headers.set("Content-Type", "application/json")
        return headers
    }

    async function getAll() {
        setLoading(true)
        try {
            const response = await fetch(getUrl(), { headers: createHeaders() })
            if (!response.ok) throw new Error(`Unable to load OpenAPI tools: HTTP ${response.status}`)
            setTools(AIAgentOpenApiToolArraySchema.parse(await response.json()))
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t["errorMessageOnRetrieve"], "error")
        } finally {
            setLoading(false)
        }
    }

    async function save(tool: AIAgentOpenApiToolModel, method: "POST" | "PUT") {
        setLoading(true)
        try {
            const validated = AIAgentOpenApiToolSchema.parse(tool)
            const response = await fetch(
                method === "POST" ? getUrl() : getUrl(validated.id),
                {
                    method,
                    headers: createHeaders(true),
                    body: JSON.stringify({
                        id: validated.id,
                        agentName: validated.agentName,
                        title: validated.title,
                        description: validated.description,
                        openApiUrl: validated.openApiUrl,
                        authenticationType: validated.authenticationType,
                        apiKeyHeaderName: validated.authenticationType === "ApiKey" ? validated.apiKeyHeaderName : null,
                        authenticationSecret: validated.authenticationSecret || null,
                        createdAt: validated.createdAt,
                    }),
                },
            )
            if (!response.ok) throw new Error(`Unable to save OpenAPI tool: HTTP ${response.status}`)
            notificationContext.showNotification(localizationContext.t["successMessageOnSave"], "success")
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t["errorMessageOnSave"], "error")
        } finally {
            await getAll()
        }
    }

    async function create(tool: AIAgentOpenApiToolModel) {
        await save(tool, "POST")
    }

    async function update(tool: AIAgentOpenApiToolModel) {
        await save(tool, "PUT")
    }

    async function remove(id: string) {
        setLoading(true)
        try {
            const validatedId = zodIdSchema.parse(id)
            const response = await fetch(getUrl(validatedId), {
                method: "DELETE",
                headers: createHeaders(),
            })
            if (!response.ok) throw new Error(`Unable to delete OpenAPI tool: HTTP ${response.status}`)
            notificationContext.showNotification(localizationContext.t["successMessageOnDelete"], "success")
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t["errorMessageOnDelete"], "error")
        } finally {
            await getAll()
        }
    }

    return (
        <AIAgentOpenApiToolsContext.Provider value={{ loading, tools, getAll, create, update, remove }}>
            {children}
        </AIAgentOpenApiToolsContext.Provider>
    )
}

const zodIdSchema = AIAgentOpenApiToolSchema.shape.id

export const useAIAgentOpenApiToolsContext = () => {
    const context = useContext(AIAgentOpenApiToolsContext)
    if (!context) {
        throw new Error("useAIAgentOpenApiToolsContext must be used within AIAgentOpenApiToolsProvider")
    }
    return context
}
