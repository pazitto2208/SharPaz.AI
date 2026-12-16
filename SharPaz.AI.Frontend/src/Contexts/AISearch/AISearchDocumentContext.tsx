/* eslint-disable react-refresh/only-export-components, react-hooks/exhaustive-deps */
import { createContext, type ReactNode, useContext, useEffect, useState } from "react"
import { useLocalizationContext } from "../Localization/LocalizationContext"
import { useNotificationContext } from "../Notification/NotificationContext"
import { useAISearchesContext } from "./AISearchesContext"
import {
    AISearchIndexingArraySchema,
    type AISearchIndexingModel,
} from "../../Schemas/AISearch/AISearchIndexingSchema"

interface IAISearchDocumentContextProps {
    loading: boolean
    indexings: AISearchIndexingModel[]
    remove: () => Promise<boolean>
}

export const AISearchDocumentContext = createContext<IAISearchDocumentContextProps | undefined>(undefined)

interface IProps {
    searchId: string
    documentId: string
    children: ReactNode
}

const BASE_URL = import.meta.env.VITE_API_AI_SEARCHES_URL
const API_KEY = import.meta.env.VITE_API_AI_SEARCHES_KEY

export function AISearchDocumentProvider({ searchId, documentId, children }: IProps) {
    const [loading, setLoading] = useState(false)
    const [indexings, setIndexings] = useState<AISearchIndexingModel[]>([])
    const notificationContext = useNotificationContext()
    const localizationContext = useLocalizationContext()
    const searchesContext = useAISearchesContext()

    useEffect(() => {
        void getAll()
    }, [searchId, documentId])

    function createHeaders() {
        const headers = new Headers()
        headers.set("x-api-key", API_KEY)
        return headers
    }

    async function getAll() {
        setLoading(true)
        setIndexings([])
        try {
            const response = await fetch(
                `${BASE_URL}/${searchId}/indexing/documents/${documentId}`,
                { headers: createHeaders() },
            )
            if (!response.ok) throw new Error(`Unable to load document indexing history: HTTP ${response.status}`)
            setIndexings(AISearchIndexingArraySchema.parse(await response.json()))
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t["errorMessageOnRetrieve"], "error")
        } finally {
            setLoading(false)
        }
    }

    async function remove() {
        setLoading(true)
        try {
            const deleted = await searchesContext.deleteDocument(searchId, documentId)
            if (deleted) setIndexings([])
            return deleted
        } finally {
            setLoading(false)
        }
    }

    return (
        <AISearchDocumentContext.Provider value={{ loading, indexings, remove }}>
            {children}
        </AISearchDocumentContext.Provider>
    )
}

export function useAISearchDocumentContext() {
    const context = useContext(AISearchDocumentContext)
    if (!context) throw new Error("useAISearchDocumentContext must be used within AISearchDocumentProvider")
    return context
}
