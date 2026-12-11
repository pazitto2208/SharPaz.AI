import { useEffect, useState, type MouseEvent, type ReactNode } from "react"
import { Role, type AgentCard, type Message, type Part } from "@a2a-js/sdk"
import { CircularProgress, Drawer, IconButton, ListItemIcon, ListItemText, Menu, MenuItem, Select, Typography, useMediaQuery, useTheme, type DrawerProps } from "@mui/material"
import { LuPanelLeftClose, LuPanelLeftOpen, LuSparkles, LuEllipsisVertical, LuSquarePen, LuTrash, LuDatabase } from "react-icons/lu"
import { v4 as uuidv4 } from "uuid"
import ChatContainer from "../../Components/Chat/ChatContainer"
import ConfirmationDialog from "../../Components/Dialogs/Confirmation/ConfirmationDialog"
import { useAIAgentsContext } from "../../Contexts/AIAgent/AIAgentsContext"
import { AIAgentProvider, useAIAgentContext } from "../../Contexts/AIAgent/AIAgentContext"
import { useConversationsContext } from "../../Contexts/Conversation/ConversationsContext"
import type { ConversationModel } from "../../Schemas/Conversation/ConversationSchema"
import { useLocalizationContext } from "../../Contexts/Localization/LocalizationContext"
import { useNavigate } from "react-router-dom"
import PressableCard from "../../Components/Cards/PressableCard"
import LoadingPage from "../Loading/page"
import { useNotificationContext } from "../../Contexts/Notification/NotificationContext"

export default function ChatPage() {
    const localizationContext = useLocalizationContext()
    const notificationContext = useNotificationContext()
    const aiAgentsContext = useAIAgentsContext()
    const conversationsContext = useConversationsContext()
    const [selectedAgent, setSelectedAgent] = useState<AgentCard | undefined>()
    const [selectedConversationId, setSelectedConversationId] = useState<string | undefined>()
    const [conversationToDelete, setConversationToDelete] = useState<ConversationModel | undefined>()
    const isMobile = useMediaQuery('(max-width:700px)')
    const [isDrawerOpen, setIsDrawerOpen] = useState<boolean>(false)
    const [chatStatus, setChatStatus] = useState<"idle" | "waiting" | "writing" | "loadingMessages">("idle")
    const navigate = useNavigate()

    useEffect(() => {
        setIsDrawerOpen(!isMobile)
    }, [isMobile])

    const handleStartNewConversationClick = () => {
        if (chatStatus !== "idle") {
            notificationContext.showNotification(localizationContext.t["chatBusyWarning"], "warning")
            return
        }
        setSelectedConversationId(undefined)
        if (isMobile) setIsDrawerOpen(false)
    }

    const handleOnConversationClick = (conversation: ConversationModel) => {
        if (chatStatus !== "idle") {
            notificationContext.showNotification(localizationContext.t["chatBusyWarning"], "warning")
            return
        }
        setSelectedConversationId(conversation.id)
        handleSelectAgentChange(conversation.agentName)
        if (isMobile) setIsDrawerOpen(false)
    }

    const handleSelectAgentChange = (agentName: string) => {
        if (chatStatus !== "idle") {
            notificationContext.showNotification(localizationContext.t["chatBusyWarning"], "warning")
            return
        }
        setSelectedAgent(aiAgentsContext.agents.find(agent => agent.name === agentName))
    }

    const hadleChatStartAnswering = async (conversationId: string) => {
        await conversationsContext.getAll()
        setSelectedConversationId(conversationId)
    }

    const handleDeleteConversation = async (conversation: ConversationModel) => {
        if (chatStatus !== "idle") {
            notificationContext.showNotification(localizationContext.t["chatBusyWarning"], "warning")
            return
        }
        if (selectedConversationId === conversation.id) setSelectedConversationId(undefined)
        await conversationsContext.remove(conversation.id)
    }

    const handleGoToAgentsClick = () => {
        if (chatStatus !== "idle") {
            notificationContext.showNotification(localizationContext.t["chatBusyWarning"], "warning")
            return
        }
        navigate('/ai-agents')
    }
    
    const handleGoToSearchesClick = () => {
        if (chatStatus !== "idle") {
            notificationContext.showNotification(localizationContext.t["chatBusyWarning"], "warning")
            return
        }
        navigate('/ai-searches')
    }

    return (
        <div
            style={{
                display: 'flex',
                flexDirection: 'row',
                width: '100%',
                height: '100%',
                overflow: 'hidden',
            }}
        >
            <ChatDrawer
                drawerProps={{
                    open: isDrawerOpen,
                    variant: isMobile ? 'temporary' : 'persistent',
                    onClose: () => setIsDrawerOpen(false)
                }}
                loading={conversationsContext.loading}
                conversations={conversationsContext.conversations}
                currentConversationId={selectedConversationId}
                onConversationClick={handleOnConversationClick}
                onDeleteConversationClick={setConversationToDelete}
                onNewConversationClick={handleStartNewConversationClick}
                onGoToAgentsClick={handleGoToAgentsClick}
                onGoToSearchesClick={handleGoToSearchesClick}
            />

            <div
                style={{
                    display: 'flex',
                    flexDirection: 'column',
                    height: '100%',
                    width: '100%',
                    padding: '0.5em',
                    gap: '0.5em',
                    overflow: 'hidden',
                }}>
                <div
                    style={{
                        display: 'flex',
                        alignItems: 'center',
                        justifyContent: 'space-between',
                        width: '100%'
                    }}
                >
                    <IconButton
                        onClick={() => setIsDrawerOpen(!isDrawerOpen)}
                    >
                        {isDrawerOpen ? <LuPanelLeftClose /> : <LuPanelLeftOpen />}
                    </IconButton>
                    <Select
                        size="small"
                        variant="outlined"
                        value={selectedAgent?.name ?? ""}
                        displayEmpty
                        disabled={aiAgentsContext.loading || aiAgentsContext.agents.length === 0}
                        onChange={event => handleSelectAgentChange(event.target.value)}
                        renderValue={value => value || localizationContext.t["selectAgent"]}
                        inputProps={{ "aria-label": localizationContext.t["selectAgent"] }}
                    >
                        {aiAgentsContext.agents.map(agent => (
                            <MenuItem key={agent.name} value={agent.name}>{agent.name}</MenuItem>
                        ))}
                    </Select>
                </div>

                <div
                    style={{
                        display: 'flex',
                        flexDirection: 'column',
                        height: '100%',
                        width: '100%',
                        overflow: 'hidden',
                    }}
                >
                    {selectedAgent ? (
                        <AIAgentProvider
                            agent={selectedAgent}
                            conversationId={selectedConversationId}
                        >
                            <Chat
                                onStartAnswering={hadleChatStartAnswering}
                                onChatStatusChange={setChatStatus}
                            />
                        </AIAgentProvider>
                    ) : (
                        <div
                            style={{
                                display: 'flex',
                                flexDirection: 'column',
                                alignItems: 'center',
                                justifyContent: 'center',
                                textAlign: 'center',
                                height: '100%',
                                width: '100%',
                                gap: '0.5em',
                            }}
                        >
                            <LuSparkles size={32} />
                            <Typography>{localizationContext.t["selectAgent"]}</Typography>
                        </div>
                    )}
                </div>
            </div>

            {conversationToDelete && (
                <ConfirmationDialog
                    title={localizationContext.t["deleteConversationDialogTitle"]}
                    description={localizationContext.t["deleteConversationDialogDescription"]}
                    onClose={() => setConversationToDelete(undefined)}
                    onConfirm={() => {
                        void handleDeleteConversation(conversationToDelete)
                        setConversationToDelete(undefined)
                    }}
                />
            )}
        </div>
    )
}

interface IDrawerProps {
    drawerProps: DrawerProps
    currentConversationId?: string
    conversations: ConversationModel[]
    loading: boolean
    onNewConversationClick: () => void
    onGoToAgentsClick: () => void
    onGoToSearchesClick: () => void
    onConversationClick: (conversation: ConversationModel) => void
    onDeleteConversationClick: (conversation: ConversationModel) => void
}

function ChatDrawer(props: IDrawerProps) {
    const [conversationMenu, setConversationMenu] = useState<{ anchor: Element, conversation: ConversationModel } | null>(null)
    const localizationContext = useLocalizationContext()
    const theme = useTheme()

    const drawerButtons: { icon: ReactNode, text: string, onClick: () => void }[] = [
        {
            icon: <LuSquarePen />,
            text: localizationContext.t["newConversation"],
            onClick: () => props.onNewConversationClick()
        },
        {
            icon: <LuSparkles />,
            text: localizationContext.t["agents"],
            onClick: () => props.onGoToAgentsClick()
        },        
        {
            icon: <LuDatabase />,
            text: localizationContext.t["searches"],
            onClick: () => props.onGoToSearchesClick()
        },
    ]

    return (
        <div
            style={{
                display: 'flex',
                width: "fit-content",
                maxWidth: '100%',
                flexShrink: 0
            }}
        >
            <Drawer
                {...props.drawerProps}
                anchor="left"
                style={{
                    maxWidth: '320px',
                    width: props.drawerProps.open ? '90vw' : 0,
                    overflow: 'hidden',
                    height: "100%",
                }}
                sx={{
                    "& .MuiDrawer-paper": {
                        position: "relative",
                        boxSizing: "border-box",
                        background: theme.palette.background.default
                    },
                }}
            >
                <div
                    style={{
                        display: 'flex',
                        flexDirection: 'column',
                        width: "100%",
                        height: "100%",
                        padding: '0.5em',
                        gap: '1em',
                        overflow: 'hidden'
                    }}
                >
                    <div
                        style={{
                            display: 'flex',
                            flexDirection: 'column',
                        }}
                    >
                        {drawerButtons.map((b, i) => (
                            <PressableCard
                                key={i}
                                onClick={b.onClick}
                                style={{
                                    display: 'flex',
                                    alignItems: 'center',
                                    gap: '0.5em'
                                }}
                            >
                                {b.icon}
                                <Typography>
                                    {b.text}
                                </Typography>
                            </PressableCard>
                        ))}
                    </div>

                    <div
                        style={{
                            display: 'flex',
                            flexDirection: 'column',
                            overflowY: "auto",
                            height: "100%",
                        }}
                    >
                        <div
                            style={{
                                display: 'flex',
                                alignItems: 'center',
                                gap: '0.5em'
                            }}
                        >
                            <Typography color="textSecondary">
                                {localizationContext.t["conversations"]}
                            </Typography>
                            {props.loading && <CircularProgress size={16} />}
                        </div>
                        <div
                            style={{
                                display: 'flex',
                                flexDirection: 'column',
                            }}
                        >
                            {props.conversations.length === 0 ? (
                                <Typography
                                    variant="body2"
                                    color="text.secondary"
                                >
                                    {localizationContext.t["noConversations"]}
                                </Typography>
                            ) : props.conversations.map(conversation => (
                                <ConversationItem
                                    key={conversation.id}
                                    isSelected={conversation.id === props.currentConversationId}
                                    conversation={conversation}
                                    onClick={() => props.onConversationClick(conversation)}
                                    onOptionsClick={(event) => setConversationMenu({ anchor: event.currentTarget, conversation })}
                                />
                            ))}
                        </div>

                    </div>
                </div>
            </Drawer>

            <Menu
                anchorEl={conversationMenu?.anchor}
                open={Boolean(conversationMenu)}
                onClose={() => setConversationMenu(null)}
            >
                <MenuItem
                    onClick={() => {
                        if (!conversationMenu) return
                        props.onDeleteConversationClick(conversationMenu.conversation)
                        setConversationMenu(null)
                    }}
                >
                    <ListItemIcon>
                        <LuTrash />
                    </ListItemIcon>
                    <ListItemText>{localizationContext.t["delete"]}</ListItemText>
                </MenuItem>
            </Menu>
        </div>
    )
}

interface IConversationItemProps {
    isSelected: boolean
    conversation: ConversationModel
    onClick: () => void
    onOptionsClick: (event: MouseEvent<SVGElement, globalThis.MouseEvent>) => void
}

function ConversationItem(props: IConversationItemProps) {
    return (
        <>
            <PressableCard
                isSelected={props.isSelected}
                onClick={props.onClick}
                style={{
                    display: 'grid',
                    gridTemplateColumns: 'auto auto',
                    alignItems: 'center',
                    justifyContent: 'space-between',
                }}
            >
                <Typography noWrap>
                    {props.conversation.title || props.conversation.agentName}
                </Typography>

                <LuEllipsisVertical
                    onClick={event => {
                        event.stopPropagation()
                        props.onOptionsClick(event)
                    }}
                />
            </PressableCard>
        </>
    )
}

interface IChatProps {
    onStartAnswering?: (conversationId: string) => void
    onChatStatusChange?: (status: "idle" | "waiting" | "writing" | "loadingMessages") => void
}

function Chat(props: IChatProps) {
    const aiAgentContext = useAIAgentContext()

    useEffect(() => {
        if (props.onChatStatusChange) {
            props.onChatStatusChange(aiAgentContext.status)
        }
        if (['writing'].includes(aiAgentContext.status)) {
            if (props.onStartAnswering) {
                props.onStartAnswering(aiAgentContext.conversationId)
            }
        }
    }, [aiAgentContext.status])

    const handleSendMessage = async (parts: Part[]) => {
        const inputMessage: Message = {
            messageId: uuidv4(),
            role: Role.ROLE_USER,
            parts,
        } as Message

        await aiAgentContext.postToAgentStream(inputMessage)
    }

    if (aiAgentContext.status === 'loadingMessages') return <LoadingPage />

    return (
        <ChatContainer
            messages={aiAgentContext.messages}
            status={aiAgentContext.status}
            inputEnabled={aiAgentContext.status === "idle"}
            attachmentOptions={{
                allowedExtentions: [
                    ".pdf", ".png", ".jpeg", ".jpg",
                    ".txt", ".md", ".csv", ".json",
                    ".xlsx", ".xls", ".docx", ".pptx",
                ],
                maxAttachments: 5,
                maxTotalSizeMB: 5,
            }}
            onSendMessage={handleSendMessage}
            onStopGeneration={aiAgentContext.cancelCurrentGeneration}
        />
    )
}
