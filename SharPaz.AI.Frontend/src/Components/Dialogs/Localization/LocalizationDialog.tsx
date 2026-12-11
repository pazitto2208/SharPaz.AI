import {
    Dialog,
    DialogContent,
    DialogTitle,
    Typography,
    FormControl,
    InputLabel,
    Select,
    MenuItem,
    Button,
    DialogActions
} from "@mui/material"
import { useState } from "react"
import { useLocalizationContext } from "../../../Contexts/Localization/LocalizationContext"
import { LuCheck, LuX } from "react-icons/lu"

interface IProps {
    onClose(): void
    onConfirm(locale: string): void
}

export default function LocalizationDialog(props: IProps) {
    const localizationContext = useLocalizationContext()
    const [selectedLocale, setSelectedLocale] = useState<string>(localizationContext.localization)

    const handleConfirm = () => {
        props.onConfirm(selectedLocale)
    }

    return (
        <Dialog
            open
            onClose={props.onClose}
        >
            <DialogTitle>
                {localizationContext.t['localizationDialogTitle']}
            </DialogTitle>

            <DialogContent>
                <div
                    style={{
                        display: 'flex',
                        flexDirection: 'column',
                        gap: '2em'
                    }}
                >
                    <Typography>
                        {localizationContext.t['localizationDialogText']}
                    </Typography>

                    <FormControl fullWidth>
                        <InputLabel id="localization-select-label">
                            {localizationContext.t['localizationSelectLabel']}
                        </InputLabel>

                        <Select
                            value={selectedLocale}
                            label={localizationContext.t['localizationSelectLabel']}
                            onChange={(e) => setSelectedLocale(e.target.value)}
                        >
                            {localizationContext.supportedLocalizations.map((locale) => (
                                <MenuItem key={locale} value={locale}>
                                    {locale}
                                </MenuItem>
                            ))}
                        </Select>
                    </FormControl>
                </div>
            </DialogContent>

            <DialogActions>
                <Button
                    onClick={props.onClose}
                    variant="outlined"
                    startIcon={<LuX />}
                >
                    {localizationContext.t['close']}
                </Button>
                <Button
                    variant="contained"
                    onClick={handleConfirm}
                    startIcon={<LuCheck />}
                >
                    {localizationContext.t['confirm']}
                </Button>
            </DialogActions>
        </Dialog>
    )
}