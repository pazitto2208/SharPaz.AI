import { useState } from "react"
import {
    Autocomplete,
    Button,
    Dialog,
    DialogActions,
    DialogContent,
    DialogTitle,
    FormControlLabel,
    Switch,
    TextField,
} from "@mui/material"
import { LuSave, LuX } from "react-icons/lu"
import { v4 as uuidv4 } from "uuid"
import { useLocalizationContext } from "../../../Contexts/Localization/LocalizationContext"
import {
    AIDocumentApiDefaultTypes,
    AIDocumentApiSchema,
    type AIDocumentApiModel,
} from "../../../Schemas/AIDocument/AIDocumentApiSchema"

interface IProps {
    data?: AIDocumentApiModel
    onClose: () => void
    onConfirm: (data: AIDocumentApiModel, type: "update" | "create") => void
}

export default function AIDocumentApiDialog({ data, onClose, onConfirm }: IProps) {
    const localizationContext = useLocalizationContext()
    const [form, setForm] = useState<AIDocumentApiModel>(data ?? {
        id: uuidv4(),
        name: "",
        apiType: "LocalPaddleOCR",
        isActive: false,
        endpoint: undefined,
        apiKey: undefined,
        createdAt: new Date().toISOString(),
    })
    const isValid = AIDocumentApiSchema.safeParse(form).success

    const handleConfirm = () => {
        if (!isValid) return
        onConfirm(data ? form : { ...form, id: uuidv4(), createdAt: new Date().toISOString() }, data ? "update" : "create")
    }

    return (
        <Dialog open onClose={onClose} fullWidth>
            <DialogTitle>
                {localizationContext.t[data ? "updateDocumentApiDialogTitle" : "createDocumentApiDialogTitle"]}
            </DialogTitle>
            <DialogContent sx={{ display: "flex", flexDirection: "column", gap: "1em" }}>
                <TextField
                    label={localizationContext.t["name"]}
                    value={form.name}
                    onChange={event => setForm(current => ({ ...current, name: event.target.value }))}
                    fullWidth
                    required
                    margin="dense"
                />
                <Autocomplete
                    freeSolo
                    options={AIDocumentApiDefaultTypes}
                    value={form.apiType}
                    onInputChange={(_, value) => setForm(current => ({
                        ...current,
                        apiType: value,
                    }))}
                    fullWidth
                    renderInput={params => (
                        <TextField
                            {...params}
                            label={localizationContext.t["apiType"]}
                            required
                        />
                    )}
                />
                <FormControlLabel
                    control={
                        <Switch
                            checked={form.isActive}
                            onChange={event => setForm(current => ({ ...current, isActive: event.target.checked }))}
                        />
                    }
                    label={localizationContext.t["active"]}
                />
                <TextField
                    label={localizationContext.t["endpoint"]}
                    value={form.endpoint ?? ""}
                    onChange={event => setForm(current => ({ ...current, endpoint: event.target.value || undefined }))}
                    fullWidth
                />
                <TextField
                    label={localizationContext.t["key"]}
                    type="password"
                    autoComplete="new-password"
                    value={form.apiKey ?? ""}
                    onChange={event => setForm(current => ({ ...current, apiKey: event.target.value || undefined }))}
                    fullWidth
                />
            </DialogContent>
            <DialogActions>
                <Button startIcon={<LuX />} onClick={onClose} variant="outlined">
                    {localizationContext.t["cancel"]}
                </Button>
                <Button variant="contained" startIcon={<LuSave />} onClick={handleConfirm} disabled={!isValid}>
                    {localizationContext.t[data ? "update" : "save"]}
                </Button>
            </DialogActions>
        </Dialog>
    )
}
