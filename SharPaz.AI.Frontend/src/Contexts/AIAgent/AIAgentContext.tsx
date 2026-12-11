import { createContext, type ReactNode, useState, useContext, useEffect, useRef } from "react"
import { v4 as uuidv4 } from "uuid"
import { Message, type AgentCard, type SendMessageRequest } from "@a2a-js/sdk"
import { ClientFactory, RestTransportFactory } from "@a2a-js/sdk/client"
import { useNotificationContext } from "../Notification/NotificationContext"
import { useLocalizationContext } from "../Localization/LocalizationContext"

interface IAIAgentContextProps {
    status: 'idle' | 'waiting' | 'writing' | 'loadingMessages'
    messages: Message[]
    agent: AgentCard
    conversationId: string
    postToAgent: (userMessage: Message) => Promise<void>
    postToAgentStream: (userMessage: Message) => Promise<void>
    cancelCurrentGeneration: () => void
    resetConversation: () => Promise<void>
}

export const AIAgentContext = createContext<IAIAgentContextProps | undefined>(undefined)

interface IAIAgentProviderProps {
    agent: AgentCard
    conversationId?: string
    initialMessages?: Message[]
    children: ReactNode
}

export const AIAgentProvider = (props: IAIAgentProviderProps) => {
    const AI_AGENTS_BASE_URL = import.meta.env.VITE_API_AI_AGENTS_URL
    const AI_AGENTS_API_KEY = import.meta.env.VITE_API_AI_AGENTS_KEY
    const CONVERSATIONS_API_URL = import.meta.env.VITE_API_CONVERSATIONS_URL.replace(/\/$/, '')
    const CONVERSATIONS_API_KEY = import.meta.env.VITE_API_CONVERSATIONS_KEY?.trim() ?? ''

    const [status, setStatus] = useState<'idle' | 'waiting' | 'writing' | 'loadingMessages'>('idle')
    const [messages, setMessages] = useState<Message[]>(props.initialMessages ?? [])
    const abortControllerRef = useRef<AbortController | null>(null)
    const notificationContext = useNotificationContext()
    const localizationContext = useLocalizationContext()
    const [conversationId, setConversationId] = useState(uuidv4())

    useEffect(() => {
        if (!props.conversationId) {
            setConversationId(uuidv4())
            setMessages([])
            return
        }

        if (props.conversationId === conversationId) return

        setConversationId(props.conversationId)
        getPreviousMessages()
    }, [props.conversationId])

    function createHeaders(accept?: string, key?: string) {
        const headers = new Headers()
        if (key) headers.set('x-api-key', key)
        if (accept) headers.set('Accept', accept)
        return headers
    }

    async function getPreviousMessages() {
        if (!props.conversationId) {
            setMessages([])
            return
        }
        setStatus('loadingMessages')
        try {
            const response = await fetch(`${CONVERSATIONS_API_URL}/${encodeURIComponent(props.conversationId)}/messages`, {
                headers: createHeaders('application/a2a+json', CONVERSATIONS_API_KEY),
            })
            if (!response.ok) {
                throw new Error(`Unable to load conversation messages: HTTP ${response.status}`)
            }

            const data = await response.json()
            if (!Array.isArray(data)) {
                throw new Error('Invalid conversation messages data')
            }
            const normalizedMessages = data.map(message => Message.fromJSON(message))
            setMessages(normalizedMessages)
        } catch (error) {
            setMessages([])
            console.error(error)
            notificationContext.showNotification(localizationContext.t['errorMessageOnRetrieve'], 'error')
        } finally {
            setStatus('idle')
        }
    }

    async function postToAgent(userMessage: Message) {
        if (status !== 'idle') return
        setStatus('waiting')
        setMessages(prev => [...prev, userMessage])

        try {
            userMessage.contextId = conversationId

            const client = await getA2AClient()

            const sendMessageRequest: SendMessageRequest = {
                message: userMessage
            } as SendMessageRequest

            const response = await client.sendMessage(sendMessageRequest)

            if (!('parts' in response)) {
                throw new Error('The A2A endpoint did not return a message')
            }

            setMessages(prev => [...prev, response])
        } catch (error) {
            console.error(error)
            notificationContext.showNotification(localizationContext.t['errorMessageOnSendMessage'], 'error')
        } finally {
            setStatus('idle')
        }
    }

    async function postToAgentStream(userMessage: Message) {
        if (status !== 'idle') return
        setStatus('waiting')
        setMessages(prev => [...prev, userMessage])
        const abortController = new AbortController()
        abortControllerRef.current = abortController

        try {
            userMessage.contextId = conversationId

            const client = await getA2AClient()

            const sendMessageRequest: SendMessageRequest = {
                message: userMessage
            } as SendMessageRequest

            const stream = client.sendMessageStream(sendMessageRequest, { signal: abortController.signal })

            let isStatusWriting = false
            for await (const event of stream) {
                if (event.payload?.$case !== 'message') continue

                const streamedMessage = {
                    ...event.payload.value,
                }

                if (!isStatusWriting && streamedMessage.parts.some(part =>
                    part.content?.$case === 'text' && part.content.value.trim() !== ''
                )) {
                    setStatus('writing')
                    isStatusWriting = true
                }

                setMessages(prev => {
                    const existingMessage = prev.find(item => item.messageId === streamedMessage.messageId)
                    const parts = [...(existingMessage?.parts ?? [])]
                    for (const part of streamedMessage.parts) {
                        const previousPart = parts.at(-1)
                        if (previousPart?.content?.$case === 'text' && part.content?.$case === 'text') {
                            parts[parts.length - 1] = {
                                ...previousPart,
                                content: {
                                    ...previousPart.content,
                                    value: previousPart.content.value + part.content.value,
                                },
                            }
                        } else {
                            parts.push(part)
                        }
                    }
                    const updatedMessage = { ...streamedMessage, parts }

                    return existingMessage
                        ? prev.map(item => item.messageId === streamedMessage.messageId ? updatedMessage : item)
                        : [...prev, updatedMessage]
                })
            }
        } catch (error) {
            if (abortController.signal.aborted) return
            setStatus('writing')
            console.error(error)
            notificationContext.showNotification(localizationContext.t['errorMessageOnSendMessage'], 'error')
        } finally {
            if (abortControllerRef.current === abortController) {
                abortControllerRef.current = null
            }
            setStatus('idle')
        }
    }

    function cancelCurrentGeneration() {
        abortControllerRef.current?.abort()
    }

    async function resetConversation() {
        if (status !== 'idle') return
        setMessages([])
        setConversationId(uuidv4())
    }

    async function getA2AClient() {
        const headers = new Headers()
        headers.set('x-api-key', AI_AGENTS_API_KEY)
        const clientFactory = new ClientFactory({
            transports: [new RestTransportFactory({
                fetchImpl: (input, init) => {
                    const request = new Request(input, init)
                    request.headers.set('x-api-key', AI_AGENTS_API_KEY)
                    request.headers.set('content-type', 'application/a2a+json')
                    return fetch(request)
                },
            })],
        })
        const client = await clientFactory.createFromAgentCard({
            ...props.agent,
            supportedInterfaces: [{
                url: `${AI_AGENTS_BASE_URL}/${encodeURIComponent(props.agent.name)}`,
                protocolBinding: 'HTTP+JSON',
                protocolVersion: '1.0',
                tenant: '',
            }],
        })
        return client
    }

    return (
        <AIAgentContext.Provider
            value={{
                agent: props.agent,
                status,
                messages,
                conversationId,
                postToAgent,
                postToAgentStream,
                cancelCurrentGeneration,
                resetConversation,
            }}
        >
            {props.children}
        </AIAgentContext.Provider>
    )
}

export const useAIAgentContext = () => {
    const context = useContext(AIAgentContext)
    if (!context) {
        throw new Error('useAIAgentContext must be used within AIAgentProvider')
    }
    return context
}