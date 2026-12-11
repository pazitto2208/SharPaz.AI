import { CardActionArea, CardContent, Card, useTheme } from "@mui/material"
import type { CSSProperties, ReactNode } from "react"

interface IProps {
    isSelected?: boolean
    cardProps?: React.ComponentProps<typeof Card>
    children: ReactNode
    style?: CSSProperties
    onClick: () => void
}

export default function PressableCard(props: IProps) {
    const theme = useTheme()

    return (
        <Card
            {...props.cardProps}
            style={{
                ...props.cardProps?.style,
                background: (props.isSelected || props.cardProps?.variant === 'elevation') ? theme.palette.background.paper : 'none',
                border: props.cardProps?.variant === 'outlined' ? `1px solid ${theme.palette.divider}` : ''
            }}
        >
            <CardActionArea
                onClick={props.onClick}
                style={{ height: '100%', width: '100%' }}
            >
                <CardContent style={props.style}>
                    {props.children}
                </CardContent>
            </CardActionArea>
        </Card>
    )
}