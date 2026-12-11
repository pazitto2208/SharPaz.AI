/* eslint-disable react-refresh/only-export-components, react-hooks/exhaustive-deps */
import { createContext, type ReactNode, useContext, useEffect, useState } from "react"
import { useLocalizationContext } from "../Localization/LocalizationContext"
import { useNotificationContext } from "../Notification/NotificationContext"
import {
    AISearchApiArraySchema,
    AISearchApiSchema,
    type AISearchApiModel,
} from "../../Schemas/AISearch/AISearchSchema"

interface IAISearchApisContextProps {
    loading: boolean
    apis: AISearchApiModel[]
    getAll: () => Promise<void>
    create: (data: AISearchApiModel) => Promise<void>
    update: (data: AISearchApiModel) => Promise<void>
    remove: (id: string) => Promise<void>
}

export const AISearchApisContext = createContext<IAISearchApisContextProps | undefined>(undefined)

interface IProps {
    children: ReactNode
}

const BASE_URL = import.meta.env.VITE_API_AI_SEARCH_APIS_URL
const API_KEY = import.meta.env.VITE_API_AI_SEARCH_APIS_KEY

export function AISearchApisProvider({ children }: IProps) {
    const [loading, setLoading] = useState(false)
    const [apis, setApis] = useState<AISearchApiModel[]>([])
    const notificationContext = useNotificationContext()
    const localizationContext = useLocalizationContext()

    useEffect(() => {
        void getAll()
    }, [])

    function createHeaders(json = false) {
        const headers = new Headers()
        headers.set("x-api-key", API_KEY)
        if (json) headers.set("Content-Type", "application/json")
        return headers
    }

    async function getAll() {
        setLoading(true)
        try {
            const response = await fetch(BASE_URL, { headers: createHeaders() })
            if (!response.ok) throw new Error(`Unable to load search APIs: HTTP ${response.status}`)
            setApis(AISearchApiArraySchema.parse(await response.json()))
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t["errorMessageOnRetrieve"], "error")
        } finally {
            setLoading(false)
        }
    }

    async function save(data: AISearchApiModel, method: "POST" | "PUT") {
        setLoading(true)
        try {
            const validated = AISearchApiSchema.parse(data)
            const response = await fetch(
                method === "POST" ? BASE_URL : `${BASE_URL}/${validated.id}`,
                {
                    method,
                    headers: createHeaders(true),
                    body: JSON.stringify(validated),
                },
            )
            if (!response.ok) throw new Error(`Unable to save search API: HTTP ${response.status}`)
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
            const validatedId = AISearchApiSchema.shape.id.parse(id)
            const response = await fetch(`${BASE_URL}/${validatedId}`, {
                method: "DELETE",
                headers: createHeaders(),
            })
            if (!response.ok) throw new Error(`Unable to delete search API: HTTP ${response.status}`)
            notificationContext.showNotification(localizationContext.t["successMessageOnDelete"], "success")
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t["errorMessageOnDelete"], "error")
        } finally {
            await getAll()
        }
    }

    return (
        <AISearchApisContext.Provider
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
        </AISearchApisContext.Provider>
    )
}

export function useAISearchApisContext() {
    const context = useContext(AISearchApisContext)
    if (!context) throw new Error("useAISearchApisContext must be used within AISearchApisProvider")
    return context
}
