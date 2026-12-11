import { Button, Dialog, DialogActions, DialogContent, DialogTitle, IconButton, Typography, useTheme } from "@mui/material"
import { LuFiles, LuSave, LuTrash, LuUndo, LuX } from "react-icons/lu"
import { useEffect, useState } from "react"
import { useLocalizationContext } from "../../../Contexts/Localization/LocalizationContext"

interface IProps {
    attachments: File[]
    onClose(): void
    onConfirm(updatedFiles: File[]): void
}

export default function ChatAttachmentsDialog(props: IProps) {
    const theme = useTheme()
    const [internAttachments, setInternAttachments] = useState<{ index: number, file: File, toBeDeleted: boolean }[]>(
        props.attachments.map((a, index) => {
            return {
                index,
                file: a,
                toBeDeleted: false
            }
        })
    )
    const [updatedFiles, setUpdatedFiles] = useState<File[]>(props.attachments)
    const localizationContext = useLocalizationContext()

    useEffect(() => {
        const sanitizedList = internAttachments
            .filter(el => el.toBeDeleted === false)
            .map(el => el.file)

        setUpdatedFiles(sanitizedList)
    }, [internAttachments])

    const handleDeleteClick = (index: number) => {
        setInternAttachments(prev =>
            prev.map(a => {
                if (a.index === index) {
                    a.toBeDeleted = !a.toBeDeleted
                }
                return a
            })
        )
    }

    return (
        <>
            <Dialog
                open
                fullWidth
            >
                <DialogTitle
                    style={{
                        display: 'flex',
                        alignItems: 'center',
                        gap: '0.5em'
                    }}
                >
                    <LuFiles />
                    {localizationContext.t['chatAttachmentsDialogTitle']}
                </DialogTitle>
                <DialogContent>
                    <div
                        style={{
                            display: 'flex',
                            flexDirection: 'column',
                            gap: '0.5em',
                        }}
                    >
                        {internAttachments.map(a => (
                            <div
                                style={{
                                    display: 'flex',
                                    alignItems: 'center',
                                    justifyContent: 'space-between',
                                    padding: '0.5em',
                                    gap: '3em',
                                    borderRadius: '1em',
                                    border: a.toBeDeleted ? `${theme.palette.error.main} 1px solid` : ''
                                }}
                                key={a.index}
                            >
                                <Typography
                                    sx={{
                                        cursor: 'pointer',
                                        '&:hover': { textDecoration: 'underline', }
                                    }}
                                >
                                    {a.file.name}
                                </Typography>
                                <IconButton
                                    onClick={() => handleDeleteClick(a.index)}
                                    color={a.toBeDeleted ? 'default' : 'error'}
                                >
                                    {a.toBeDeleted ? <LuUndo /> : <LuTrash />}
                                </IconButton>
                            </div>
                        ))}
                    </div>
                </DialogContent>
                <DialogActions>
                    <Button
                        startIcon={<LuX />}
                        onClick={props.onClose}
                    >
                        {localizationContext.t['close']}
                    </Button>
                    <Button
                        variant="contained"
                        startIcon={<LuSave />}
                        onClick={() => props.onConfirm(updatedFiles)}
                        disabled={updatedFiles.length === props.attachments.length}
                    >
                        {localizationContext.t['save']}
                    </Button>
                </DialogActions>
            </Dialog>
        </>
    )
}