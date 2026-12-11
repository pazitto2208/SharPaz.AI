import {
    Autocomplete,
    Button,
    Dialog,
    DialogActions,
    DialogContent,
    DialogTitle,
    TextField,
} from "@mui/material"
import { useState } from "react"
import { v4 as uuidv4 } from "uuid"
import { LuSave, LuX } from "react-icons/lu"
import { useLocalizationContext } from "../../../Contexts/Localization/LocalizationContext"
import {
    AIAgentApiDefaultTypes,
    AIAgentApiSchema,
    type AIAgentApiModel,
} from "../../../Schemas/AIAgent/AIAgentApiSchema"

interface AIAgentApiDialogProps {
    data?: AIAgentApiModel
    onClose: () => void
    onConfirm: (data: AIAgentApiModel, type: "update" | "create") => void
}

export default function AIAgentApiDialog(props: AIAgentApiDialogProps) {
    const localizationContext = useLocalizationContext()
    const [form, setForm] = useState<AIAgentApiModel>(props.data ?? {
        id: uuidv4(),
        name: "",
        apiType: "Llamasharp",
        endpoint: undefined,
        key: undefined,
        createdAt: new Date().toISOString(),
    })
    const isFormValid = AIAgentApiSchema.safeParse(form).success

    const handleConfirm = () => {
        if (!isFormValid) return

        const data = props.data
            ? form
            : { ...form, id: uuidv4(), createdAt: new Date().toISOString() }
        props.onConfirm(data, props.data ? "update" : "create")
    }

    return (
        <Dialog open onClose={props.onClose} fullWidth>
            <DialogTitle>
                {localizationContext.t[props.data ? "updateApiDialogTitle" : "createApiDialogTitle"]}
            </DialogTitle>
            <DialogContent
                style={{
                    display: "flex",
                    flexDirection: "column",
                    gap: "1em",
                    marginTop: 8,
                }}
            >
                <TextField
                    label={localizationContext.t["name"]}
                    value={form.name}
                    onChange={event => setForm(current => ({ ...current, name: event.target.value }))}
                    fullWidth
                    margin="dense"
                    required
                />
                <Autocomplete
                    freeSolo
                    options={AIAgentApiDefaultTypes}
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
                <TextField
                    label={localizationContext.t["endpoint"]}
                    value={form.endpoint ?? ""}
                    onChange={event => setForm(current => ({
                        ...current,
                        endpoint: event.target.value || undefined,
                    }))}
                    fullWidth
                />
                <TextField
                    label={localizationContext.t["key"]}
                    value={form.key ?? ""}
                    onChange={event => setForm(current => ({
                        ...current,
                        key: event.target.value || undefined,
                    }))}
                    type="password"
                    autoComplete="new-password"
                    fullWidth
                />
            </DialogContent>
            <DialogActions>
                <Button
                    startIcon={<LuX />}
                    onClick={props.onClose}
                    variant="outlined"
                >
                    {localizationContext.t["cancel"]}
                </Button>
                <Button
                    variant="contained"
                    startIcon={<LuSave />}
                    onClick={handleConfirm}
                    disabled={!isFormValid}
                >
                    {localizationContext.t[props.data ? "update" : "save"]}
                </Button>
            </DialogActions>
        </Dialog>
    )
}
