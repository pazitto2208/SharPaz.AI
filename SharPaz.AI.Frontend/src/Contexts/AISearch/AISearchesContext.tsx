import { createContext, type ReactNode, useContext, useEffect, useState } from "react"
import { useLocalizationContext } from "../Localization/LocalizationContext"
import { useNotificationContext } from "../Notification/NotificationContext"
import {
    AISearchArraySchema,
    AISearchResultArraySchema,
    AISearchSchema,
    AISearchTypeSchema,
    type AISearchModel,
    type AISearchResultModel,
    type AISearchTypeModel,
} from "../../Schemas/AISearch/AISearchSchema"

interface IAISearchesContextProps {
    loading: boolean
    searches: AISearchModel[]
    getAll: () => Promise<void>
    create: (data: AISearchModel) => Promise<void>
    update: (data: AISearchModel) => Promise<void>
    remove: (id: string) => Promise<void>
    uploadDocument: (searchId: string, file: File) => Promise<string | undefined>
    deleteDocument: (searchId: string, parentId: string) => Promise<boolean>
    query: (searchId: string, query: string, top: number, searchType: AISearchTypeModel) => Promise<AISearchResultModel[]>
}

export const AISearchesContext = createContext<IAISearchesContextProps | undefined>(undefined)

interface IProps {
    children: ReactNode
}

const BASE_URL = import.meta.env.VITE_API_AI_SEARCHES_URL
const API_KEY = import.meta.env.VITE_API_AI_SEARCHES_KEY

export function AISearchesProvider({ children }: IProps) {
    const [loading, setLoading] = useState(false)
    const [searches, setSearches] = useState<AISearchModel[]>([])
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
            if (!response.ok) throw new Error(`Unable to load searches: HTTP ${response.status}`)
            setSearches(AISearchArraySchema.parse(await response.json()))
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t["errorMessageOnRetrieve"], "error")
        } finally {
            setLoading(false)
        }
    }

    async function save(data: AISearchModel, method: "POST" | "PUT") {
        setLoading(true)
        try {
            const validated = AISearchSchema.parse(data)
            const response = await fetch(
                method === "POST" ? BASE_URL : `${BASE_URL}/${validated.id}`,
                {
                    method,
                    headers: createHeaders(true),
                    body: JSON.stringify(validated),
                },
            )
            if (!response.ok) throw new Error(`Unable to save search: HTTP ${response.status}`)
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
            const validatedId = AISearchSchema.shape.id.parse(id)
            const response = await fetch(`${BASE_URL}/${validatedId}`, {
                method: "DELETE",
                headers: createHeaders(),
            })
            if (!response.ok) throw new Error(`Unable to delete search: HTTP ${response.status}`)
            notificationContext.showNotification(localizationContext.t["successMessageOnDelete"], "success")
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t["errorMessageOnDelete"], "error")
        } finally {
            await getAll()
        }
    }

    async function uploadDocument(searchId: string, file: File): Promise<string | undefined> {
        setLoading(true)
        try {
            const formData = new FormData()
            formData.append("file", file)
            const response = await fetch(`${BASE_URL}/${searchId}/documents`, {
                method: "POST",
                headers: createHeaders(),
                body: formData,
            })
            if (!response.ok) throw new Error(`Unable to upload document: HTTP ${response.status}`)
            const result = await response.json()
            const parentId = AISearchSchema.shape.id.parse(result.parentId)
            notificationContext.showNotification(localizationContext.t["searchUploadSuccess"], "success")
            return parentId
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t["searchUploadError"], "error")
        } finally {
            setLoading(false)
        }
    }

    async function deleteDocument(searchId: string, parentId: string): Promise<boolean> {
        setLoading(true)
        try {
            const response = await fetch(`${BASE_URL}/${searchId}/documents/${parentId}`, {
                method: "DELETE",
                headers: createHeaders(),
            })
            if (!response.ok) throw new Error(`Unable to delete indexed document: HTTP ${response.status}`)
            notificationContext.showNotification(localizationContext.t["successMessageOnDelete"], "success")
            return true
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t["errorMessageOnDelete"], "error")
            return false
        } finally {
            setLoading(false)
        }
    }

    async function query(
        searchId: string,
        text: string,
        top: number,
        searchType: AISearchTypeModel,
    ) {
        try {
            const validatedType = AISearchTypeSchema.parse(searchType)
            const response = await fetch(`${BASE_URL}/${searchId}/query`, {
                method: "POST",
                headers: createHeaders(true),
                body: JSON.stringify({ query: text, top, searchType: validatedType }),
            })
            if (!response.ok) throw new Error(`Unable to query search index: HTTP ${response.status}`)
            return AISearchResultArraySchema.parse(await response.json())
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t["searchQueryError"], "error")
            return []
        }
    }

    return (
        <AISearchesContext.Provider
            value={{
                loading,
                searches,
                getAll,
                create: data => save(data, "POST"),
                update: data => save(data, "PUT"),
                remove,
                uploadDocument,
                deleteDocument,
                query,
            }}
        >
            {children}
        </AISearchesContext.Provider>
    )
}

export function useAISearchesContext() {
    const context = useContext(AISearchesContext)
    if (!context) throw new Error("useAISearchesContext must be used within AISearchesProvider")
    return context
}
