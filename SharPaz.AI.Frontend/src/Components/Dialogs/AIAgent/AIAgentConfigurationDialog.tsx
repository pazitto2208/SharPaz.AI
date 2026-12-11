import {
    Button,
    Dialog,
    DialogActions,
    DialogContent,
    DialogTitle,
    FormControl,
    FormControlLabel,
    InputLabel,
    MenuItem,
    Select,
    Switch,
    TextField,
    Typography,
} from "@mui/material"
import { useState } from "react"
import { v4 as uuidv4 } from "uuid"
import { LuSave, LuX } from "react-icons/lu"
import { useLocalizationContext } from "../../../Contexts/Localization/LocalizationContext"
import type { AIAgentApiModel } from "../../../Schemas/AIAgent/AIAgentApiSchema"
import {
    AIAgentConfigurationSchema,
    type AIAgentConfigurationModel,
} from "../../../Schemas/AIAgent/AIAgentConfigurationSchema"

interface AIAgentConfigurationDialogProps {
    agentName: string
    apis: AIAgentApiModel[]
    data?: AIAgentConfigurationModel
    onClose: () => void
    onConfirm: (data: AIAgentConfigurationModel, type: "update" | "create") => void
}

export default function AIAgentConfigurationDialog(props: AIAgentConfigurationDialogProps) {
    const localizationContext = useLocalizationContext()
    const [form, setForm] = useState<AIAgentConfigurationModel>(props.data ?? {
        id: uuidv4(),
        agentName: props.agentName,
        isActive: false,
        modelId: "",
        aiAgentApiId: props.apis[0]?.id ?? "",
        contextSize: undefined,
        temperature: undefined,
        topP: undefined,
        maxOutputTokens: undefined,
        presencePenalty: undefined,
        topK: undefined,
        createdAt: new Date().toISOString(),
    })

    const isFormValid = AIAgentConfigurationSchema.safeParse(form).success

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
                {localizationContext.t[props.data ? "updateConfigurationDialogTitle" : "createConfigurationDialogTitle"]}
            </DialogTitle>
            <DialogContent
                style={{
                    display: "flex",
                    flexDirection: "column",
                    gap: "1em",
                }}
            >
                <FormControl fullWidth required margin="dense">
                    <InputLabel id="configuration-api-label">{localizationContext.t["api"]}</InputLabel>
                    <Select
                        labelId="configuration-api-label"
                        label={localizationContext.t["api"]}
                        value={form.aiAgentApiId}
                        onChange={event => setForm(current => ({
                            ...current,
                            aiAgentApiId: event.target.value,
                        }))}
                    >
                        {props.apis.map(api => (
                            <MenuItem key={api.id} value={api.id}>
                                {api.name} ({api.apiType})
                            </MenuItem>
                        ))}
                    </Select>
                </FormControl>
                {!props.apis.length && (
                    <Typography variant="body2" color="text.secondary">
                        {localizationContext.t["noApisAvailableForConfiguration"]}
                    </Typography>
                )}
                <FormControlLabel
                    control={
                        <Switch
                            checked={form.isActive}
                            onChange={event => setForm(current => ({
                                ...current,
                                isActive: event.target.checked,
                            }))}
                        />
                    }
                    label={localizationContext.t["active"]}
                />
                <TextField
                    label={localizationContext.t["modelId"]}
                    value={form.modelId}
                    onChange={event => setForm(current => ({
                        ...current,
                        modelId: event.target.value,
                    }))}
                    fullWidth
                    required
                />
                <TextField
                    label={localizationContext.t["contextSize"]}
                    type="number"
                    slotProps={{ htmlInput: { min: 0, step: 1 } }}
                    value={form.contextSize ?? ""}
                    onChange={event => setForm(current => ({
                        ...current,
                        contextSize: event.target.value === "" ? undefined : Number(event.target.value),
                    }))}
                    fullWidth
                />
                <TextField
                    label={localizationContext.t["temperature"]}
                    type="number"
                    slotProps={{ htmlInput: { step: "any" } }}
                    value={form.temperature ?? ""}
                    onChange={event => setForm(current => ({
                        ...current,
                        temperature: event.target.value === "" ? undefined : Number(event.target.value),
                    }))}
                    fullWidth
                />
                <TextField
                    label={localizationContext.t["topP"]}
                    type="number"
                    slotProps={{ htmlInput: { step: "any" } }}
                    value={form.topP ?? ""}
                    onChange={event => setForm(current => ({
                        ...current,
                        topP: event.target.value === "" ? undefined : Number(event.target.value),
                    }))}
                    fullWidth
                />
                <TextField
                    label={localizationContext.t["maxOutputTokens"]}
                    type="number"
                    slotProps={{ htmlInput: { step: 1 } }}
                    value={form.maxOutputTokens ?? ""}
                    onChange={event => setForm(current => ({
                        ...current,
                        maxOutputTokens: event.target.value === "" ? undefined : Number(event.target.value),
                    }))}
                    fullWidth
                />
                <TextField
                    label={localizationContext.t["presencePenalty"]}
                    type="number"
                    slotProps={{ htmlInput: { step: "any" } }}
                    value={form.presencePenalty ?? ""}
                    onChange={event => setForm(current => ({
                        ...current,
                        presencePenalty: event.target.value === "" ? undefined : Number(event.target.value),
                    }))}
                    fullWidth
                />
                <TextField
                    label={localizationContext.t["topK"]}
                    type="number"
                    slotProps={{ htmlInput: { step: 1 } }}
                    value={form.topK ?? ""}
                    onChange={event => setForm(current => ({
                        ...current,
                        topK: event.target.value === "" ? undefined : Number(event.target.value),
                    }))}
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
