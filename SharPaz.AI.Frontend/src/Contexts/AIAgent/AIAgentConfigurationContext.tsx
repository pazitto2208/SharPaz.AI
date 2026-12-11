import { createContext, type ReactNode, useState, useContext, useEffect } from "react"
import { useNotificationContext } from "../Notification/NotificationContext"
import { useLocalizationContext } from "../Localization/LocalizationContext"
import { AIAgentConfigurationArraySchema, AIAgentConfigurationSchema, type AIAgentConfigurationModel } from "../../Schemas/AIAgent/AIAgentConfigurationSchema"
import type { AgentCard } from "@a2a-js/sdk"

interface IAIAgentConfigurationContextProps {
    loading: boolean
    configuration?: AIAgentConfigurationModel
    configurations: AIAgentConfigurationModel[]
    get: () => Promise<void>
    create: (data: AIAgentConfigurationModel) => Promise<void>
    update: (data: AIAgentConfigurationModel) => Promise<void>
    remove: (id: string) => Promise<void>
}

export const AIAgentConfigurationContext = createContext<IAIAgentConfigurationContextProps | undefined>(undefined)

interface IAIAgentConfigurationProviderProps {
    agent: AgentCard
    children: ReactNode
}

export const AIAgentConfigurationProvider = ({ agent, children }: IAIAgentConfigurationProviderProps) => {
    const BASE_URL = import.meta.env.VITE_API_AI_AGENT_CONFIGURATIONS_URL
    const AGENTS_BASE_URL = import.meta.env.VITE_API_AI_AGENTS_URL
    const API_KEY = import.meta.env.VITE_API_AI_AGENT_CONFIGURATIONS_KEY
    const [loading, setLoading] = useState<boolean>(false)
    const [configuration, setConfiguration] = useState<AIAgentConfigurationModel | undefined>(undefined)
    const [configurations, setConfigurations] = useState<AIAgentConfigurationModel[]>([])
    const notificationContext = useNotificationContext()
    const localizationContext = useLocalizationContext()

    useEffect(() => {
        get()
    }, [agent.name])

    function createHeaders(json = false) {
        const headers = new Headers()
        headers.set('x-api-key', API_KEY)
        if (json) headers.set('Content-Type', 'application/json')
        return headers
    }                                  

    async function get() {
        setLoading(true)
        try {
            const validatedName = AIAgentConfigurationSchema.shape.agentName.parse(agent.name)
            const response = await fetch(`${AGENTS_BASE_URL}/${encodeURIComponent(validatedName)}/configurations`, { headers: createHeaders() })
            if (!response.ok) {
                throw new Error(`Unable to load configurations by agent name: HTTP ${response.status}`)
            }

            const data = AIAgentConfigurationArraySchema.parse(await response.json())
            setConfigurations(data)
            setConfiguration(data.find(item => item.isActive))
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t['errorMessageOnRetrieve'], 'error')
            setConfigurations([])
            setConfiguration(undefined)
        } finally {
            setLoading(false)
        }
    }

    async function create(data: AIAgentConfigurationModel) {
        setLoading(true)
        try {
            const validated = AIAgentConfigurationSchema.parse(data)
            const response = await fetch(BASE_URL, {
                method: 'POST',
                headers: createHeaders(true),
                body: JSON.stringify(validated),
            })
            if (!response.ok) {
                throw new Error(`Unable to create configuration: HTTP ${response.status}`)
            }

            notificationContext.showNotification(localizationContext.t['successMessageOnSave'], 'success')
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t['errorMessageOnSave'], 'error')
        } finally {
            get()
        }
    }

    async function update(data: AIAgentConfigurationModel) {
        setLoading(true)
        try {
            const validated = AIAgentConfigurationSchema.parse(data)
            const response = await fetch(`${BASE_URL}/${encodeURIComponent(validated.id)}`, {
                method: 'PUT',
                headers: createHeaders(true),
                body: JSON.stringify(validated),
            })
            if (!response.ok) {
                throw new Error(`Unable to update configuration: HTTP ${response.status}`)
            }

            notificationContext.showNotification(localizationContext.t['successMessageOnSave'], 'success')
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t['errorMessageOnSave'], 'error')
        } finally {
            get()
        }
    }

    async function remove(id: string) {
        setLoading(true)
        try {
            const validatedId = AIAgentConfigurationSchema.shape.id.parse(id)
            const response = await fetch(`${BASE_URL}/${encodeURIComponent(validatedId)}`, {
                method: 'DELETE',
                headers: createHeaders(),
            })
            if (!response.ok) {
                throw new Error(`Unable to delete configuration: HTTP ${response.status}`)
            }

            notificationContext.showNotification(localizationContext.t['successMessageOnDelete'], 'success')
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t['errorMessageOnDelete'], 'error')
        } finally {
            get()
        }
    }

    return (
        <AIAgentConfigurationContext.Provider value={{ loading, configuration, configurations, get, create, update, remove }}>
            {children}
        </AIAgentConfigurationContext.Provider>
    )
}

export const useAIAgentConfigurationContext = () => {
    const context = useContext(AIAgentConfigurationContext)
    if (!context) {
        throw new Error('useAIAgentConfigurationContext must be used within AIAgentConfigurationProvider')
    }
    return context
}
