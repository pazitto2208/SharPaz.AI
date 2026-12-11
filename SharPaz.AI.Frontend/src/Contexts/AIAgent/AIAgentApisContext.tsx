import { createContext, type ReactNode, useState, useContext, useEffect } from "react"
import { useNotificationContext } from "../Notification/NotificationContext"
import { useLocalizationContext } from "../Localization/LocalizationContext"
import { AIAgentApiArraySchema, AIAgentApiSchema, type AIAgentApiModel } from "../../Schemas/AIAgent/AIAgentApiSchema"

interface IAIAgentApisContextProps {
    loading: boolean
    apis: AIAgentApiModel[]
    getAll: () => Promise<void>
    create: (data: AIAgentApiModel) => Promise<void>
    update: (data: AIAgentApiModel) => Promise<void>
    remove: (id: string) => Promise<void>
}

export const AIAgentApiContext = createContext<IAIAgentApisContextProps | undefined>(undefined)

interface IAIAgentApisProviderProps {
    children: ReactNode
}

export const AIAgentApisProvider = ({ children }: IAIAgentApisProviderProps) => {
    const BASE_URL = import.meta.env.VITE_API_AI_AGENT_APIS_URL
    const API_KEY = import.meta.env.VITE_API_AI_AGENT_APIS_KEY
    const [loading, setLoading] = useState<boolean>(false)
    const [apis, setApis] = useState<AIAgentApiModel[]>([])
    const notificationContext = useNotificationContext()
    const localizationContext = useLocalizationContext()

    useEffect(() => {
        getAll()
    }, [])

    function createHeaders(json = false) {
        const headers = new Headers()
        headers.set('x-api-key', API_KEY)
        if (json) headers.set('Content-Type', 'application/json')
        return headers
    }

    async function getAll() {
        setLoading(true)
        try {
            const response = await fetch(BASE_URL, { headers: createHeaders() })
            if (!response.ok) {
                throw new Error(`Unable to load APIs: HTTP ${response.status}`)
            }

            const data = AIAgentApiArraySchema.parse(await response.json())
            setApis(data)
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t['errorMessageOnRetrieve'], 'error')
        } finally {
            setLoading(false)
        }
    }

    async function create(data: AIAgentApiModel) {
        setLoading(true)
        try {
            const validated = AIAgentApiSchema.parse(data)
            const response = await fetch(BASE_URL, {
                method: 'POST',
                headers: createHeaders(true),
                body: JSON.stringify(validated),
            })
            if (!response.ok) {
                throw new Error(`Unable to create API: HTTP ${response.status}`)
            }

            notificationContext.showNotification(localizationContext.t['successMessageOnSave'], 'success')
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t['errorMessageOnSave'], 'error')
        } finally {
            getAll()
        }
    }

    async function update(data: AIAgentApiModel) {
        setLoading(true)
        try {
            const validated = AIAgentApiSchema.parse(data)
            const response = await fetch(`${BASE_URL}/${encodeURIComponent(validated.id)}`, {
                method: 'PUT',
                headers: createHeaders(true),
                body: JSON.stringify(validated),
            })
            if (!response.ok) {
                throw new Error(`Unable to update API: HTTP ${response.status}`)
            }

            notificationContext.showNotification(localizationContext.t['successMessageOnSave'], 'success')
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t['errorMessageOnSave'], 'error')
        } finally {
            getAll()
        }
    }

    async function remove(id: string) {
        setLoading(true)
        try {
            const validatedId = AIAgentApiSchema.shape.id.parse(id)
            const response = await fetch(`${BASE_URL}/${encodeURIComponent(validatedId)}`, {
                method: 'DELETE',
                headers: createHeaders(),
            })
            if (!response.ok) {
                throw new Error(`Unable to delete API: HTTP ${response.status}`)
            }

            notificationContext.showNotification(localizationContext.t['successMessageOnDelete'], 'success')
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t['errorMessageOnDelete'], 'error')
        } finally {
            getAll()
        }
    }

    return (
        <AIAgentApiContext.Provider value={{ loading, apis, getAll, create, update, remove }}>
            {children}
        </AIAgentApiContext.Provider>
    )
}

export const useAIAgentApisContext = () => {
    const context = useContext(AIAgentApiContext)
    if (!context) {
        throw new Error('useAIAgentApisContext must be used within AIAgentApisProvider')
    }
    return context
}
