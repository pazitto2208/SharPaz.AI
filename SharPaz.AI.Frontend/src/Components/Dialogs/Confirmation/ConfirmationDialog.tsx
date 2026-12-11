import { Button, Dialog, DialogActions, DialogContent, DialogTitle, Typography } from "@mui/material"
import { LuSave, LuX } from "react-icons/lu"
import { useLocalizationContext } from "../../../Contexts/Localization/LocalizationContext"

interface IProps {
    title: string
    description: string
    content?: React.ReactNode
    onClose: () => void
    onConfirm: () => void
}

export default function ConfirmationDialog(props: IProps) {
    const localizationContext = useLocalizationContext()

    return (
        <Dialog open onClose={props.onClose} fullWidth>
            <DialogTitle>{props.title}</DialogTitle>
            <DialogContent>
                <div
                    style={{
                        display: 'flex',
                        flexDirection: 'column',
                        gap: '1em',
                    }}
                >
                    <Typography>{props.description}</Typography>
                    {props.content}
                </div>
            </DialogContent>
            <DialogActions>
                <Button
                    startIcon={<LuX />}
                    onClick={() => props.onClose()}
                    variant="outlined"
                >
                    {localizationContext.t['cancel']}
                </Button>
                <Button
                    variant="contained"
                    startIcon={<LuSave />}
                    onClick={() => props.onConfirm()}
                >
                    {localizationContext.t['confirm']}
                </Button>
            </DialogActions>
        </Dialog>
    )
}