import { createContext, type ReactNode, useState, useContext, useEffect } from "react"
import type { AgentCard } from "@a2a-js/sdk"
import { useNotificationContext } from "../Notification/NotificationContext"
import { useLocalizationContext } from "../Localization/LocalizationContext"
import { AIAgentInstructionsArraySchema, AIAgentInstructionsSchema, type AIAgentInstructionsModel } from "../../Schemas/AIAgent/AIAgentInstructionsSchema"

interface IAIAgentInstructionsContextProps {
    loading: boolean
    agent: AgentCard
    activeInstruction?: AIAgentInstructionsModel | null
    instructions: AIAgentInstructionsModel[]
    getAll: () => Promise<void>
    create: (data: AIAgentInstructionsModel) => Promise<void>
    update: (data: AIAgentInstructionsModel) => Promise<void>
    remove: (id: string) => Promise<void>
}

export const AIAgentInstructionsContext = createContext<IAIAgentInstructionsContextProps | undefined>(undefined)

interface IAIAgentInstructionsProviderProps {
    agent: AgentCard
    children: ReactNode
}

export const AIAgentInstructionsProvider = (props: IAIAgentInstructionsProviderProps) => {
    const BASE_URL = import.meta.env.VITE_API_AI_AGENTS_URL
    const API_KEY = import.meta.env.VITE_API_AI_AGENTS_KEY
    const [loading, setLoading] = useState<boolean>(false)
    const [instructions, setInstructions] = useState<AIAgentInstructionsModel[]>([])
    const [activeInstruction, setActiveInstruction] = useState<AIAgentInstructionsModel | null | undefined>(null)
    const notificationContext = useNotificationContext()
    const localizationContext = useLocalizationContext()

    useEffect(() => {
        getAll()
    }, [])

    useEffect(() => {
        setActiveInstruction(instructions.find(instruction => instruction.isActive))
    }, [instructions])

    async function getAll() {
        setLoading(true)
        try {
            const url = new URL(`${BASE_URL}/${props.agent.name}/instructions`)
            const headers = new Headers()
            headers.set('x-api-key', API_KEY)

            const response = await fetch(url, { headers })

            if (!response.ok) {
                throw new Error(`Unable to load instructions: HTTP ${response.status}`)
            }

            const json = await response.json()
            const result = AIAgentInstructionsArraySchema.safeParse(json)

            if (!result.success) {
                throw new Error(`Invalid instructions data`)
            } 

            setInstructions(result.data)
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t['errorMessageOnRetrieve'], 'error')
        } finally {
            setLoading(false)
        }
    }

    async function create(data: AIAgentInstructionsModel) {
        setLoading(true)
        try {
            const validation = AIAgentInstructionsSchema.safeParse(data)
            if (!validation.success) {
                throw new Error(`Invalid instructions data`)
            }
            
            const url = new URL(`${BASE_URL}/${props.agent.name}/instructions`)
            const headers = new Headers()
            headers.set('x-api-key', API_KEY)
            headers.set('Content-Type', 'application/json')

            const response = await fetch(url, {
                method: 'POST',
                headers,
                body: JSON.stringify(data)
            })

            if (!response.ok) {
                throw new Error(`Unable to create instructions: HTTP ${response.status}`)
            }
            notificationContext.showNotification(localizationContext.t['successMessageOnSave'], 'success')
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t['errorMessageOnSave'], 'error')
        } finally {
            getAll()
        }
    }

    async function update(data: AIAgentInstructionsModel) {
        setLoading(true)
        try {
            const validation = AIAgentInstructionsSchema.safeParse(data)
            if (!validation.success) {
                throw new Error(`Invalid instructions data`)
            }
            
            const url = new URL(`${BASE_URL}/${props.agent.name}/instructions/${data.id}`)
            const headers = new Headers()
            headers.set('x-api-key', API_KEY)
            headers.set('Content-Type', 'application/json')

            const response = await fetch(url, {
                method: 'PUT',
                headers,
                body: JSON.stringify(data)
            })

            if (!response.ok) {
                throw new Error(`Unable to update instructions: HTTP ${response.status}`)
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
            const url = new URL(`${BASE_URL}/${props.agent.name}/instructions/${id}`)
            const headers = new Headers()
            headers.set('x-api-key', API_KEY)

            const response = await fetch(url, {
                method: 'DELETE',
                headers
            })

            if (!response.ok) {
                throw new Error(`Unable to delete instructions: HTTP ${response.status}`)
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
        <AIAgentInstructionsContext.Provider
            value={{
                agent: props.agent,
                loading,
                activeInstruction,
                instructions,
                getAll,
                create,
                update,
                remove
            }}
        >
            {props.children}
        </AIAgentInstructionsContext.Provider>
    )
}

export const useAIAgentInstructionsContext = () => {
    const context = useContext(AIAgentInstructionsContext)
    if (!context) {
        throw new Error('useAIAgentInstructionsContext must be used within AIAgentInstructionsProvider')
    }
    return context
}