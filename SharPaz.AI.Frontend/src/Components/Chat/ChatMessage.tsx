import { Message, Role } from "@a2a-js/sdk"
import { Card, CardContent, Typography, Chip, TableContainer, Paper, Table, TableHead, TableBody, TableRow, TableCell, useTheme, CircularProgress } from "@mui/material"
import { LuPaperclip, LuWrench } from "react-icons/lu"
import ReactMarkdown, { type Components, type ExtraProps } from "react-markdown"
import rehypeRaw from "rehype-raw"
import remarkGfm from "remark-gfm"
import { useLocalizationContext } from "../../Contexts/Localization/LocalizationContext"
import CodeBlock from "./CodeBlock"
import { useState, type ReactNode } from "react"
import PressableCard from "../Cards/PressableCard"

interface IProps {
    loading?: boolean
    message?: Message
    onClick?: () => void
}

export function ChatMessage(props: IProps) {
    const isUserMessage = props.message?.role === Role.ROLE_USER

    return (
        <>
            {isUserMessage
                ? <UserChatMessage {...props} />
                : <AssistantChatMessage {...props} />
            }
        </>
    )
}

function UserChatMessage(props: IProps) {
    const theme = useTheme()

    const textParts = props.message?.parts.filter(part => part.content?.$case === 'text')
    const fileParts = props.message?.parts.filter(part => part.content?.$case === 'raw')

    return (
        <>
            <div
                style={{
                    display: 'flex',
                    justifyContent: 'flex-end',
                    width: '100%',
                    margin: '0.2em 0'
                }}
            >
                <Card
                    style={{
                        background: theme.palette.primary.main,
                        color: theme.palette.primary.contrastText,
                        display: 'flex',
                        flexDirection: 'column',
                        width: 'fit-content',
                        maxWidth: '820px',
                    }}
                >
                    <CardContent
                        style={{
                            display: 'flex',
                            flexDirection: 'column',
                            width: '100%',
                            gap: '0.5em',
                        }}
                    >
                        {[...textParts ?? []]
                            .filter(part => part.content?.value?.trim() !== '')
                            .map((part, index) => {
                                return (
                                    <Typography
                                        key={index}
                                        variant="body1"
                                        component="div"
                                    >
                                        {part.content?.value}
                                    </Typography>
                                )
                            })}

                        {!!fileParts?.length && (
                            <div
                                style={{ display: 'flex', gap: '0.5em', flexWrap: 'wrap' }}
                            >
                                {fileParts.map((part, index) => (
                                    <Chip
                                        key={index}
                                        icon={<LuPaperclip />}
                                        label={part.filename || part.mediaType}
                                        color="primary"
                                    />
                                ))}
                            </div>
                        )}
                    </CardContent>
                </Card>
            </div>
        </>
    )
}

function AssistantChatMessage(props: IProps) {
    const theme = useTheme()
    const localizationContext = useLocalizationContext()

    // console.log(props.message)

    const textParts = props.message?.parts.filter(part => part.content?.$case === 'text' && part.content.value.trim())
    const functionCallParts = props.message?.parts.filter(part => part.content?.$case === 'data' && part.content?.value.$type === "functionCall")

    if (textParts?.length === 0 && functionCallParts?.length === 0) return

    return (
        <>
            <div
                style={{
                    display: 'flex',
                    justifyContent: 'flex-start',
                    width: '100%',
                    margin: '0.5em 0'
                }}
            >
                <Card
                    style={{
                        background: theme.palette.background.default,
                        display: 'flex',
                        flexDirection: 'column',
                        width: 'fit-content',
                        maxWidth: '820px',
                    }}
                >
                    <CardContent
                        style={{
                            display: 'flex',
                            flexDirection: props.loading ? 'row' : 'column',
                            alignItems: props.loading ? 'center' : '',
                            width: '100%',
                            gap: '1em',
                        }}
                    >
                        {props.loading ? (
                            <>
                                <CircularProgress size={'1em'} />
                                <Typography>
                                    {localizationContext.t['waitingChatMessage']}
                                </Typography>
                            </>
                        ) : (
                            <>
                                {[...textParts ?? []]
                                    .filter(part => part.content?.value?.trim() !== '')
                                    .map((part, index) => {
                                        return (
                                            <Typography
                                                key={index}
                                                variant="body1"
                                                component="div"
                                                style={{
                                                    display: 'flex',
                                                    flexDirection: 'column',
                                                    gap: '0.5em',
                                                    width: '100%'
                                                }}
                                            >
                                                <ReactMarkdown
                                                    components={{
                                                        reasoning: ({ children }) => <ReasoningBlock>{children}</ReasoningBlock>,
                                                        a: (anchorProps) => (
                                                            <a
                                                                {...anchorProps}
                                                                target="_blank"
                                                                rel="noopener noreferrer"
                                                            />
                                                        ),
                                                        pre: ({ children }) => <CodeBlock children={children} />,
                                                        table: ({ children }) => (
                                                            <TableContainer
                                                                component={Paper}
                                                                variant="outlined"
                                                                style={{
                                                                    maxHeight: '400px'
                                                                }}
                                                            >
                                                                <Table
                                                                    size="small"
                                                                    stickyHeader
                                                                    style={{
                                                                        overflow: 'auto',

                                                                    }}
                                                                >
                                                                    {children}
                                                                </Table>
                                                            </TableContainer>
                                                        ),
                                                        thead: ({ children }) => <TableHead>{children}</TableHead>,
                                                        tbody: ({ children }) => <TableBody>{children}</TableBody>,
                                                        tr: ({ children }) => <TableRow>{children}</TableRow>,
                                                        th: ({ children }) => <TableCell sx={{ fontWeight: "bold", whiteSpace: 'nowrap' }}>{children}</TableCell>,
                                                        td: ({ children }) => <TableCell>{children}</TableCell>,
                                                    } as Components & {
                                                        reasoning: (props: React.ClassAttributes<HTMLDivElement> & React.HTMLAttributes<HTMLDivElement> & ExtraProps) => ReactNode
                                                    }}
                                                    rehypePlugins={[rehypeRaw]}
                                                    remarkPlugins={[remarkGfm]}
                                                    skipHtml={true}
                                                    children={part.content?.value?.replace(/\n*<\/reasoning>/g, '\n\n</reasoning>')}
                                                />
                                            </Typography>
                                        )
                                    })}


                                {!!functionCallParts?.length && (
                                    <div>
                                        <Typography
                                            variant="body2"
                                            color="textSecondary"
                                        >
                                            {localizationContext.t['functionCalls']}
                                        </Typography>
                                        <div
                                            style={{
                                                display: 'flex',
                                                alignItems: 'center',
                                                gap: '.5em',
                                                flexWrap: 'wrap'
                                            }}
                                        >
                                            {functionCallParts?.map((fc, index) => (
                                                <Chip
                                                    icon={<LuWrench />}
                                                    key={index}
                                                    label={fc.content?.value.name}
                                                    style={{
                                                        width: 'fit-content'
                                                    }}
                                                />
                                            ))}
                                        </div>
                                    </div>
                                )}
                            </>
                        )}
                    </CardContent>
                </Card>
            </div>
        </>
    )
}


function ReasoningBlock(props: React.ClassAttributes<HTMLDivElement> & React.HTMLAttributes<HTMLDivElement> & ExtraProps) {
    const [isOpen, setIsOpen] = useState(false)
    const localizationContext = useLocalizationContext()

    return (
        <div>
            <Typography
                variant="body2"
                color="textSecondary"
            >
                {localizationContext.t['reasoning']}
            </Typography>
            <PressableCard
                cardProps={{
                    variant: 'elevation'
                }}
                onClick={() => setIsOpen(!isOpen)}
                style={{
                    maxHeight: !isOpen ? '5em' : '',
                    overflowY: 'auto'
                }}
            >
                <Typography
                    variant="body2"
                    component={'div'}
                    color={!isOpen ? "textSecondary" : 'textPrimary'}
                >
                    {props.children}
                </Typography>
            </PressableCard>
        </div>
    )
}