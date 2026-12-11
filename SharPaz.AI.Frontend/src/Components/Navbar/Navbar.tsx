import { Link, useLocation, useNavigate } from "react-router-dom"
import { LuSparkles, LuLanguages, LuMenu, LuMessageCircle, LuDatabase, LuFileText } from 'react-icons/lu'
import { type ReactNode, useState } from "react"
import Drawer from "@mui/material/Drawer"
import { Button, IconButton, Typography, useTheme } from "@mui/material"
import { useLocalizationContext } from "../../Contexts/Localization/LocalizationContext"
import LocalizationDialog from "../Dialogs/Localization/LocalizationDialog"
import PressableCard from "../Cards/PressableCard"

export default function Navbar() {
    const [drawerOpen, setDrawerOpen] = useState<boolean>(false)
    const [localizationDialogOpen, setLocalizationDialogOpen] = useState<boolean>(false)
    const location = useLocation()
    const theme = useTheme()
    const navigate = useNavigate()
    const localizationContext = useLocalizationContext()
    const drawerLinks: { to: string, title: string, icon: ReactNode }[] = [
        {
            to: '/ai-agents',
            title: localizationContext.t['agents'],
            icon: <LuSparkles />
        },
        {
            to: '/ai-searches',
            title: localizationContext.t['searches'],
            icon: <LuDatabase />
        },
        {
            to: '/ai-documents',
            title: localizationContext.t['documents'],
            icon: <LuFileText />
        },
        {
            to: '/ai-agents/chat',
            title: localizationContext.t['chat'],
            icon: <LuMessageCircle />
        },
    ]

    if (location.pathname === '/auth') return null

    return (
        <>
            <div
                style={{
                    borderBottom: `1px solid ${theme.palette.divider}`,
                }}
            >
                <div
                    style={{
                        display: 'flex',
                        alignItems: 'center',
                        justifyContent: 'space-between',
                        padding: '0.5em'
                    }}
                >
                    <Link
                        to={'/'}
                        style={{
                            display: 'flex',
                            alignItems: 'center',
                            justifyContent: 'center',
                            borderRadius: '0.8em'
                        }}
                    >
                        <img
                            src="/Images/logo.png"
                            style={{ width: '3em', height: '3em', borderRadius: 'inherit' }}
                        />
                    </Link>
                    <IconButton
                        onClick={() => setDrawerOpen(true)}
                        style={{ color: theme.palette.text.primary }}
                    >
                        <LuMenu />
                    </IconButton>
                </div>
            </div>

            <Drawer
                open={drawerOpen}
                anchor="right"
                onClose={() => setDrawerOpen(false)}
            >
                <div
                    style={{
                        display: 'flex',
                        flexDirection: 'column',
                        width: '100vw',
                        maxWidth: '320px',
                        height: '100%',
                        padding: '0.5em',
                        justifyContent: 'space-between',
                        background: theme.palette.background.default,
                        color: theme.palette.text.primary,
                    }}
                >
                    <div
                        style={{ display: 'grid' }}
                    >
                        {drawerLinks.map((link, i) => (
                            <PressableCard
                                key={i}
                                isSelected={location.pathname === link.to
                                    || (link.to === '/ai-agents' && location.pathname.startsWith('/ai-agents/'))
                                    || (link.to === '/ai-searches' && location.pathname.startsWith('/ai-searches/'))
                                    || (link.to === '/ai-documents' && location.pathname.startsWith('/ai-documents/'))}
                                onClick={() => {
                                    navigate(link.to)
                                    setDrawerOpen(false)
                                }}
                                style={{
                                    display: 'flex',
                                    alignItems: 'center',
                                    gap: '0.5em'
                                }}
                            >
                                {link.icon}
                                <Typography>
                                    {link.title}
                                </Typography>
                            </PressableCard>
                        ))}
                    </div>
                    <div
                        style={{
                            display: 'flex',
                            flexDirection: 'column',
                            gap: '0.5em',
                            alignItems: 'center'
                        }}
                    >
                        <Button
                            startIcon={<LuLanguages />}
                            onClick={() => setLocalizationDialogOpen(true)}
                            variant="contained"
                        >
                            {localizationContext.t['chooseLanguage']}
                        </Button>
                    </div>
                </div>
            </Drawer>

            {localizationDialogOpen && (
                <LocalizationDialog
                    onClose={() => setLocalizationDialogOpen(false)}
                    onConfirm={(l) => {
                        setLocalizationDialogOpen(false)
                        localizationContext.chooseLocalization(l)
                    }}
                />
            )}
        </>
    )
}