import { createContext, type ReactNode, useState, useEffect, useContext } from "react"
import { useNotificationContext } from "../Notification/NotificationContext"
import { useLocalizationContext } from "../Localization/LocalizationContext"
import type { AgentCard } from "@a2a-js/sdk"

interface IAIAgentsContextProps {
    loading: boolean
    agents: AgentCard[]
    getAgents: () => Promise<void>
}

export const AIAgentsContext = createContext<IAIAgentsContextProps | undefined>(undefined)

interface IAIAgentsProviderProps {
    children: ReactNode
}

const BASE_URL = import.meta.env.VITE_API_AI_AGENTS_URL
const API_KEY = import.meta.env.VITE_API_AI_AGENTS_KEY

export const AIAgentsProvider = ({ children }: IAIAgentsProviderProps) => {
    const [loading, setLoading] = useState<boolean>(false)
    const [agents, setAgents] = useState<AgentCard[]>([])
    const notificationContext = useNotificationContext()
    const localizationContext = useLocalizationContext()

    useEffect(() => {
        getAgents()
    }, [])

    async function getAgents() {
        setLoading(true)

        try {
            const headers = new Headers()
            headers.set('x-api-key', API_KEY)
            const response = await fetch(`${BASE_URL}`, { headers })
            if (!response.ok) {
                throw new Error(`Unable to load agents: HTTP ${response.status}`)
            }

            const data = await response.json()
            if (!Array.isArray(data)) {
                throw new Error("Invalid response format")
            }
            setAgents(data)
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t['errorMessageOnRetrieve'], 'error')
            setAgents([])
        } finally {
            setLoading(false)
        }
    }

    return (
        <AIAgentsContext.Provider
            value={{
                agents,
                loading,
                getAgents,
            }}
        >
            {children}
        </AIAgentsContext.Provider>
    )
}

export const useAIAgentsContext = () => {
    const context = useContext(AIAgentsContext)
    if (!context) {
        throw new Error('useAIAgentsContext must be used within AIAgentsProvider')
    }
    return context
}