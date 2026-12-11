import { ThemeProvider, createTheme, type ThemeOptions } from "@mui/material/styles"
import { Outlet } from "react-router-dom"
import { NotificationProvider } from "./Contexts/Notification/NotificationContext"
import Typography from "@mui/material/Typography"
import CssBaseline from "@mui/material/CssBaseline"

const themeOptions: ThemeOptions = {
    typography: {
        fontFamily: 'Roboto, sans-serif',
        allVariants: {
            fontFamily: 'Roboto, sans-serif',
        },
    },
    palette: {
        mode: 'dark',
        background: {
            paper: '#202020',
        },
        primary: {
            main: '#0F7A88',
        },
    },
    shape: {
        borderRadius: '1em',
    },
    components: {
        MuiCssBaseline: {
            styleOverrides: {
                '*': {
                    boxShadow: 'none !important',
                    scrollbarColor: 'rgba(75, 75, 75, 0.8) transparent !important'
                },
                '*::before': {
                    boxShadow: 'none !important',
                },
                '*::after': {
                    boxShadow: 'none !important',
                },
            },
        },
        MuiCardContent: {
            styleOverrides: {
                root: {
                    '&:last-child': {
                        paddingBottom: '0',
                    },
                    padding: '1em !important',
                },
            },
        },
        MuiButton: {
            styleOverrides: {
                root: {
                    textTransform: 'none',
                    fontSize: 'medium',
                    fontWeight: 600,
                },
            },
        },
        MuiSkeleton: {
            defaultProps: {
                variant: 'rectangular',
            },
            styleOverrides: {
                root: {
                    borderRadius: '1em',
                    flex: 1,
                    height: '100%',
                    width: '100%',
                },
            },
        },
        MuiTableContainer: {
            styleOverrides: {
                root: {
                    borderRadius: '1em',
                },
            }
        },
        MuiTable: {
            styleOverrides: {
                root: {
                    borderCollapse: 'collapse',
                    borderStyle: 'hidden',
                },
            }
        },
    },
}

export default function App() {
    const theme = createTheme(themeOptions)

    return (
        <>
            <ThemeProvider theme={theme}>
                <CssBaseline />
                <NotificationProvider>
                    <Typography
                        component="div"
                        className='body'
                    >
                        <Outlet />
                    </Typography>
                </NotificationProvider>
            </ThemeProvider>
        </>
    )
}