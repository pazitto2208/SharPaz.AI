import { createContext, type ReactNode, useCallback, useContext, useState } from "react"
import { useLocalizationContext } from "../Localization/LocalizationContext"
import { useNotificationContext } from "../Notification/NotificationContext"
import {
    AISearchIndexingArraySchema,
    type AISearchIndexingModel,
} from "../../Schemas/AISearch/AISearchIndexingSchema"

interface IAISearchIndexingsContextProps {
    loading: boolean
    indexings: AISearchIndexingModel[]
    getAllLatest: (searchId: string) => Promise<void>
}

export const AISearchIndexingsContext = createContext<IAISearchIndexingsContextProps | undefined>(undefined)

interface IProps {
    children: ReactNode
}

const BASE_URL = import.meta.env.VITE_API_AI_SEARCHES_URL
const API_KEY = import.meta.env.VITE_API_AI_SEARCHES_KEY

function createHeaders() {
    const headers = new Headers()
    headers.set("x-api-key", API_KEY)
    return headers
}

export function AISearchIndexingsProvider({ children }: IProps) {
    const [loading, setLoading] = useState(false)
    const [indexings, setIndexings] = useState<AISearchIndexingModel[]>([])
    const notificationContext = useNotificationContext()
    const localizationContext = useLocalizationContext()

    const getAllLatest = useCallback(async (searchId: string) => {
        setLoading(true)
        setIndexings([])
        try {
            const response = await fetch(`${BASE_URL}/${searchId}/indexing`, {
                headers: createHeaders(),
            })
            if (!response.ok) throw new Error(`Unable to load document indexing statuses: HTTP ${response.status}`)
            setIndexings(AISearchIndexingArraySchema.parse(await response.json()))
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t["errorMessageOnRetrieve"], "error")
        } finally {
            setLoading(false)
        }
    }, [localizationContext.t, notificationContext])

    return (
        <AISearchIndexingsContext.Provider value={{ loading, indexings, getAllLatest }}>
            {children}
        </AISearchIndexingsContext.Provider>
    )
}

export function useAISearchIndexingsContext() {
    const context = useContext(AISearchIndexingsContext)
    if (!context) throw new Error("useAISearchIndexingsContext must be used within AISearchIndexingsProvider")
    return context
}
