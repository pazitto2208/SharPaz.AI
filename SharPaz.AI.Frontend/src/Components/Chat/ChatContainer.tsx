import { Part, type Message } from "@a2a-js/sdk"
import { useTheme, Typography, Badge, IconButton } from "@mui/material"
import { useState, type FormEvent, type ChangeEvent, useRef, type MouseEvent } from "react"
import { LuPlus, LuFiles, LuChevronRight, LuSquare } from "react-icons/lu"
import { useNotificationContext } from "../../Contexts/Notification/NotificationContext"
import { useLocalizationContext } from "../../Contexts/Localization/LocalizationContext"
import ChatAttachmentsDialog from "../Dialogs/Chat/ChatAttachmentsDialog"
import { Buffer } from "buffer"
    ; import { ChatMessage } from "./ChatMessage"
(globalThis as typeof globalThis & { Buffer: typeof Buffer }).Buffer = Buffer

interface IProps {
    status: 'idle' | 'waiting' | 'writing' | 'loadingMessages'
    messages: Message[]
    inputEnabled: boolean
    attachmentOptions?: {
        maxAttachments?: number
        maxTotalSizeMB?: number
        allowedExtentions?: string[]
    }
    onSendMessage: (message: Part[]) => void
    onStopGeneration: () => void
}

export default function ChatContainer(props: IProps) {
    const theme = useTheme()
    const localizationContext = useLocalizationContext()
    const notificationContenxt = useNotificationContext()
    const [inputText, setInputText] = useState<string>('')
    const [chatInputAttachments, setChatInputAttachments] = useState<File[]>([])
    const [chatAttachmentsDialogOpen, setChatAttachmentsDialogOpen] = useState(false)
    const fileInputRef = useRef<HTMLInputElement | null>(null)

    const handleSubmitMessage = async (e: FormEvent<HTMLFormElement>) => {
        e.preventDefault()

        if (!props.inputEnabled || inputText === '' || props.status !== 'idle') return

        const fileParts: Part[] = await Promise.all(
            chatInputAttachments.map(async file => {
                const arrayBuffer = await file.arrayBuffer()
                const bytes = new Uint8Array(arrayBuffer)
                const buffer = Buffer.from(bytes)

                const part: Part = {
                    content: {
                        $case: 'raw',
                        value: buffer,
                    },
                    filename: file.name,
                    mediaType: file.type,
                    metadata: {
                        size: file.size,
                        lastModified: file.lastModified,
                        type: file.type,
                        name: file.name,
                    },
                }
                return part
            })
        )
        const textPart: Part = {
            content: {
                $case: 'text',
                value: inputText,
            }
        } as Part

        const parts: Part[] = [
            ...fileParts,
            textPart
        ]

        props.onSendMessage(parts)

        setInputText('')
        setChatInputAttachments([])
    }

    const handleChatInputAttachmentClick = (e: MouseEvent<HTMLButtonElement>) => {
        e.preventDefault()
        fileInputRef.current?.click()
    }

    const handleChatInputAttachmentChange = (e: ChangeEvent<HTMLInputElement>) => {
        if (!e.target.files) return
        if (!props.attachmentOptions) return

        const newFiles = Array.from(e.target.files)

        if (newFiles.length === 0) return

        const existingKeys = new Set(
            chatInputAttachments.map(f => `${f.name}-${f.size}-${f.lastModified}`)
        )
        const filesToAdd = newFiles.filter(
            file => !existingKeys.has(`${file.name}-${file.size}-${file.lastModified}`)
        )

        if (!!props.attachmentOptions?.allowedExtentions?.length) {
            const invalidFiles = newFiles.filter(file => {
                const extension = '.' + file.name.split('.').pop()?.toLowerCase()
                return !props.attachmentOptions?.allowedExtentions?.includes(extension)
            })

            if (invalidFiles.length > 0) {
                notificationContenxt.showNotification(
                    localizationContext.t['onlyFilesAllowed'].replace('{extensions}', props.attachmentOptions?.allowedExtentions.join(', ')),
                    'warning'
                )
                return
            }
        }

        if (props.attachmentOptions?.maxAttachments) {
            if (chatInputAttachments.length + filesToAdd.length > props.attachmentOptions.maxAttachments) {
                notificationContenxt.showNotification(localizationContext.t['maxAttachmentsLimit'].replace('{max}', props.attachmentOptions?.maxAttachments.toString()), 'warning')
                return
            }
        }

        if (props.attachmentOptions?.maxTotalSizeMB) {
            const totalSize = [...chatInputAttachments, ...filesToAdd]
                .reduce((size, file) => size + file.size, 0)
            const maxTotalSize = props.attachmentOptions.maxTotalSizeMB * 1024 * 1024

            if (totalSize > maxTotalSize) {
                notificationContenxt.showNotification(
                    localizationContext.t['maxTotalAttachmentSizeLimit'].replace('{max}', props.attachmentOptions.maxTotalSizeMB.toString()),
                    'warning'
                )
                return
            }
        }

        setChatInputAttachments(prev => {
            return [...prev, ...filesToAdd]
        })

        if (fileInputRef.current) {
            fileInputRef.current.value = ''
        }
    }

    return (
        <>
            <div
                style={{
                    display: 'flex',
                    flexDirection: 'column',
                    height: '100%',
                    width: '100%',
                    overflow: 'hidden',
                }}
            >
                {!!props.messages.length ? (
                    <div
                        style={{
                            display: 'flex',
                            flexDirection: 'column',
                            height: '100%',
                            width: '100%',
                            overflow: 'auto',
                        }}
                    >
                        {props.messages
                            .map((message, index) => (
                                <ChatMessage
                                    key={index}
                                    message={message}
                                />
                            ))}
                        {props.status === 'waiting' && <ChatMessage loading />}
                    </div>
                ) : (
                    <div
                        style={{
                            display: 'flex',
                            flexDirection: 'column',
                            alignItems: 'center',
                            justifyContent: 'center',
                            height: '100%',
                            width: '100%',
                            gap: '0.5em',
                            textAlign: 'center',
                        }}
                    >
                        <Typography
                            variant="h4"
                        >
                            {localizationContext.t['welcomeMessage']}
                        </Typography>
                    </div>
                )}

                <div
                    style={{
                        display: 'flex',
                        flexDirection: 'column',
                        alignItems: 'center',
                        width: '100%',
                    }}
                >
                    <Typography variant="caption" color="textSecondary" align="center">
                        {localizationContext.t['aiContentWarning']}
                    </Typography>
                    <form
                        onSubmit={handleSubmitMessage}
                        style={{
                            display: 'flex',
                            flexDirection: 'column',
                            padding: '0.5em',
                            gap: '0.5em',
                            borderRadius: '1.5em',
                            width: '100%',
                            background: theme.palette.background.paper,
                            color: theme.palette.text.primary,
                            border: `1px solid ${theme.palette.divider}`,
                        }}
                    >
                        <input
                            placeholder={localizationContext.t['chatInputPlaceholder']}
                            autoComplete='off'
                            maxLength={1000}
                            value={inputText}
                            onChange={(e) => setInputText(e.target.value)}
                            style={{
                                padding: '0.5em',
                                border: 'none',
                                background: 'none',
                                outline: 'none',
                                resize: 'none',
                                fontSize: 'medium',
                                color: 'inherit'
                            }}
                        />
                        <div
                            style={{
                                display: 'flex',
                                justifyContent: 'space-between',
                            }}
                        >
                            <div>
                                {props.attachmentOptions && (
                                    <>
                                        <input
                                            accept={props.attachmentOptions.allowedExtentions?.join(',')}
                                            ref={fileInputRef}
                                            type="file"
                                            multiple
                                            style={{ display: 'none' }}
                                            onChange={handleChatInputAttachmentChange}
                                        />
                                        <IconButton
                                            onClick={handleChatInputAttachmentClick}
                                            disabled={!props.inputEnabled}
                                            size="small"
                                        >
                                            <LuPlus />
                                        </IconButton>
                                        {chatInputAttachments.length > 0 && (
                                            <IconButton
                                                onClick={() => setChatAttachmentsDialogOpen(true)}
                                                size="small"
                                            >
                                                <LuFiles />
                                                <Badge
                                                    badgeContent={chatInputAttachments.length}
                                                    color="primary"
                                                    overlap="circular"
                                                    sx={{
                                                        position: 'absolute',
                                                        top: 4,
                                                        right: 4,
                                                    }}
                                                />
                                            </IconButton>
                                        )}
                                    </>
                                )}
                            </div>
                            {props.status === 'idle' ? (
                                <IconButton
                                    disabled={!props.inputEnabled || inputText === ''}
                                    size="small"
                                    sx={{
                                        backgroundColor: (theme) => theme.palette.primary.main,
                                        color: (theme) => theme.palette.primary.contrastText,
                                        '&:hover': {
                                            backgroundColor: (theme) => theme.palette.primary.dark,
                                        },
                                    }}
                                    type="submit"
                                >
                                    <LuChevronRight />
                                </IconButton>
                            ) : (
                                <IconButton
                                    aria-label={localizationContext.t['stopGeneration']}
                                    title={localizationContext.t['stopGeneration']}
                                    size="small"
                                    sx={{
                                        backgroundColor: (theme) => theme.palette.error.main,
                                        color: (theme) => theme.palette.error.contrastText,
                                        '&:hover': {
                                            backgroundColor: (theme) => theme.palette.error.dark,
                                        },
                                    }}
                                    onClick={props.onStopGeneration}
                                >
                                    <LuSquare />
                                </IconButton>
                            )}
                        </div>
                    </form>
                </div>
            </div>


            {chatAttachmentsDialogOpen &&
                <ChatAttachmentsDialog
                    attachments={chatInputAttachments}
                    onClose={() => setChatAttachmentsDialogOpen(false)}
                    onConfirm={(updatedFiles) => {
                        setChatInputAttachments(updatedFiles)
                        setChatAttachmentsDialogOpen(false)
                    }}
                />
            }
        </>
    )
}
