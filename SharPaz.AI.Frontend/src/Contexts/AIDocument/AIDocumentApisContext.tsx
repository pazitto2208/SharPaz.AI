/* eslint-disable react-refresh/only-export-components, react-hooks/exhaustive-deps */
import { createContext, type ReactNode, useContext, useEffect, useState } from "react"
import { useLocalizationContext } from "../Localization/LocalizationContext"
import { useNotificationContext } from "../Notification/NotificationContext"
import {
    AIDocumentApiArraySchema,
    AIDocumentApiSchema,
    type AIDocumentApiModel,
} from "../../Schemas/AIDocument/AIDocumentApiSchema"

interface IAIDocumentApisContextProps {
    loading: boolean
    apis: AIDocumentApiModel[]
    getAll: () => Promise<void>
    create: (data: AIDocumentApiModel) => Promise<void>
    update: (data: AIDocumentApiModel) => Promise<void>
    remove: (id: string) => Promise<void>
}

export const AIDocumentApisContext = createContext<IAIDocumentApisContextProps | undefined>(undefined)

interface IProps {
    children: ReactNode
}

const BASE_URL = import.meta.env.VITE_API_AI_DOCUMENT_APIS_URL
const API_KEY = import.meta.env.VITE_API_AI_DOCUMENT_APIS_KEY

export function AIDocumentApisProvider({ children }: IProps) {
    const [loading, setLoading] = useState(false)
    const [apis, setApis] = useState<AIDocumentApiModel[]>([])
    const notificationContext = useNotificationContext()
    const localizationContext = useLocalizationContext()

    useEffect(() => {
        void getAll()
    }, [])

    function createHeaders(json = false) {
        const headers = new Headers()
        if (API_KEY) headers.set("x-api-key", API_KEY)
        if (json) headers.set("Content-Type", "application/json")
        return headers
    }

    async function getAll() {
        setLoading(true)
        try {
            const response = await fetch(BASE_URL, { headers: createHeaders() })
            if (!response.ok) throw new Error(`Unable to load document APIs: HTTP ${response.status}`)
            setApis(AIDocumentApiArraySchema.parse(await response.json()))
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t["errorMessageOnRetrieve"], "error")
        } finally {
            setLoading(false)
        }
    }

    async function save(data: AIDocumentApiModel, method: "POST" | "PUT") {
        setLoading(true)
        try {
            const validated = AIDocumentApiSchema.parse(data)
            const response = await fetch(
                method === "POST" ? BASE_URL : `${BASE_URL}/${encodeURIComponent(validated.id)}`,
                {
                    method,
                    headers: createHeaders(true),
                    body: JSON.stringify(validated),
                },
            )
            if (!response.ok) throw new Error(`Unable to save document API: HTTP ${response.status}`)
            notificationContext.showNotification(localizationContext.t["successMessageOnSave"], "success")
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t["errorMessageOnSave"], "error")
        } finally {
            await getAll()
        }
    }

    async function remove(id: string) {
        setLoading(true)
        try {
            const validatedId = AIDocumentApiSchema.shape.id.parse(id)
            const response = await fetch(`${BASE_URL}/${encodeURIComponent(validatedId)}`, {
                method: "DELETE",
                headers: createHeaders(),
            })
            if (!response.ok) throw new Error(`Unable to delete document API: HTTP ${response.status}`)
            notificationContext.showNotification(localizationContext.t["successMessageOnDelete"], "success")
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t["errorMessageOnDelete"], "error")
        } finally {
            await getAll()
        }
    }

    return (
        <AIDocumentApisContext.Provider
            value={{
                loading,
                apis,
                getAll,
                create: data => save(data, "POST"),
                update: data => save(data, "PUT"),
                remove,
            }}
        >
            {children}
        </AIDocumentApisContext.Provider>
    )
}

export function useAIDocumentApisContext() {
    const context = useContext(AIDocumentApisContext)
    if (!context) throw new Error("useAIDocumentApisContext must be used within AIDocumentApisProvider")
    return context
}
