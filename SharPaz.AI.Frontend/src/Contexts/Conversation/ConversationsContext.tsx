import { createContext, type ReactNode, useContext, useEffect, useState } from "react"
import { useLocalizationContext } from "../Localization/LocalizationContext"
import { useNotificationContext } from "../Notification/NotificationContext"
import { ConversationArraySchema, type ConversationModel } from "../../Schemas/Conversation/ConversationSchema"

interface IConversationsContextProps {
    loading: boolean
    conversations: ConversationModel[]
    getAll: () => Promise<void>
    remove: (id: string) => Promise<void>
}

export const ConversationsContext = createContext<IConversationsContextProps | undefined>(undefined)

interface IConversationsProviderProps {
    children: ReactNode
}

export const ConversationsProvider = ({ children }: IConversationsProviderProps) => {
    const CONVERSATIONS_API_URL = import.meta.env.VITE_API_CONVERSATIONS_URL.replace(/\/$/, '')
    const API_KEY = import.meta.env.VITE_API_CONVERSATIONS_KEY?.trim() ?? ''
    const [loading, setLoading] = useState<boolean>(false)
    const [conversations, setConversations] = useState<ConversationModel[]>([])
    const notificationContext = useNotificationContext()
    const localizationContext = useLocalizationContext()

    function createHeaders(accept?: string) {
        const headers = new Headers()
        if (API_KEY) headers.set('x-api-key', API_KEY)
        if (accept) headers.set('Accept', accept)
        return headers
    }

    useEffect(() => {
        getAll()
    }, [])

    async function getAll() {
        setLoading(true)
        try {
            const response = await fetch(CONVERSATIONS_API_URL, { headers: createHeaders() })
            if (!response.ok) {
                throw new Error(`Unable to load conversations: HTTP ${response.status}`)
            }

            const result = ConversationArraySchema.safeParse(await response.json())
            if (!result.success) {
                throw new Error('Invalid conversations data')
            }
            setConversations(result.data)
        } catch (error) {
            console.error(error)
            setConversations([])
            notificationContext.showNotification(localizationContext.t['errorMessageOnRetrieve'], 'error')
        } finally {
            setLoading(false)
        }
    }

    async function remove(id: string) {
        setLoading(true)
        try {
            const response = await fetch(`${CONVERSATIONS_API_URL}/${encodeURIComponent(id)}`, {
                method: 'DELETE',
                headers: createHeaders(),
            })
            if (!response.ok) {
                throw new Error(`Unable to delete conversation: HTTP ${response.status}`)
            }

            setConversations(current => current.filter(conversation => conversation.id !== id))
            notificationContext.showNotification(localizationContext.t['successMessageOnDelete'], 'success')
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t['errorMessageOnDelete'], 'error')
        } finally {
            setLoading(false)
        }
    }

    return (
        <ConversationsContext.Provider
            value={{
                loading,
                conversations,
                getAll,
                remove,
            }}
        >
            {children}
        </ConversationsContext.Provider>
    )
}

export const useConversationsContext = () => {
    const context = useContext(ConversationsContext)
    if (!context) {
        throw new Error('useConversationsContext must be used within ConversationsProvider')
    }
    return context
}