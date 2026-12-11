import { Alert, Snackbar } from "@mui/material"
import { createContext, useContext, useState, type ReactNode } from "react"

interface INotificationContextProps {
    showNotification: (message: string, type: 'success' | 'error' | 'warning' | 'info') => void
}

export const NotificationContext = createContext<INotificationContextProps | undefined>(undefined)

interface IProps {
    children: ReactNode
}

export const NotificationProvider = (props: IProps) => {
    const [notification, setNotification] = useState<{ message: string, type: 'success' | 'error' | 'warning' | 'info' } | undefined>(undefined)

    const showNotification = (message: string, type: 'success' | 'error' | 'warning' | 'info') => {
        setNotification({ message, type })
    }

    return (
        <NotificationContext.Provider
            value={{
                showNotification
            }}
        >
            <Snackbar
                anchorOrigin={{ horizontal: "right", vertical: "top" }}
                open={notification !== undefined}
                onClose={() => setNotification(undefined)}
                autoHideDuration={3000}>
                {notification && <Alert severity={notification.type}>{notification.message}</Alert>}
            </Snackbar>
            {props.children}
        </NotificationContext.Provider>
    )
}

export const useNotificationContext = () => {
    const context = useContext(NotificationContext)

    if (!context) {
        throw new Error('useNotificationContext must be used within an NotificationProvider')
    }

    return context
}