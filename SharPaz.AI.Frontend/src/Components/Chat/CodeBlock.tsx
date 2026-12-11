import { IconButton, Paper, Tooltip, Typography, useTheme } from "@mui/material"
import { Children, isValidElement, useState, type ReactNode } from "react"
import { LuCheck, LuCopy } from "react-icons/lu"
import { useLocalizationContext } from "../../Contexts/Localization/LocalizationContext"
import { useNotificationContext } from "../../Contexts/Notification/NotificationContext"

interface IProps {
    children: ReactNode
}

function getTextContent(node: ReactNode): string {
    if (typeof node === 'string' || typeof node === 'number') return String(node)
    if (Array.isArray(node)) return node.map(getTextContent).join('')
    if (isValidElement<{ children?: ReactNode }>(node)) return getTextContent(node.props.children)
    return ''
}

export default function CodeBlock({ children }: IProps) {
    const theme = useTheme()
    const localizationContext = useLocalizationContext()
    const codeElement = Children.toArray(children).find(child => isValidElement(child))
    const codeProps = codeElement && isValidElement<{ className?: string; children?: ReactNode }>(codeElement)
        ? codeElement.props
        : undefined
    const language = codeProps?.className?.match(/language-(\S+)/)?.[1]
    const code = getTextContent(codeProps?.children ?? children)

    return (
        <Paper
            variant="outlined"
            sx={{
                display: 'flex',
                flexDirection: 'column',
                boxSizing: 'border-box',
                width: 'fit-content',
                maxWidth: '100%',
                overflow: 'hidden',
                backgroundColor: theme.palette.action.hover,
            }}
        >
            <div
                style={{
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'space-between',
                    width: '100%',
                    gap: '1em',
                    padding: '0.25em 0.5em',
                    borderBottom: `1px solid ${theme.palette.divider}`,
                }}
            >
                <Typography variant="caption" color="text.secondary">
                    {language ?? localizationContext.t['code']}
                </Typography>
                <Tooltip title={localizationContext.t['copyCode']}>
                    <IconButton
                        aria-label={localizationContext.t['copyCode']}
                        onClick={() => navigator.clipboard.writeText(code)}
                        size="small"
                    >
                        {<LuCopy />}
                    </IconButton>
                </Tooltip>
            </div>
            <pre
                style={{
                    display: 'flex',
                    boxSizing: 'border-box',
                    margin: 0,
                    padding: '0.75em',
                    maxWidth: '100%',
                    width: '100%',
                    overflowX: 'auto',
                }}
            >
                {children}
            </pre>
        </Paper>
    )
}
