import { useState } from "react"
import {
    Button,
    Dialog,
    DialogActions,
    DialogContent,
    DialogTitle,
    FormControl,
    InputLabel,
    MenuItem,
    Select,
    TextField,
} from "@mui/material"
import { v4 as uuidv4 } from "uuid"
import { LuSave, LuX } from "react-icons/lu"
import { useLocalizationContext } from "../../../Contexts/Localization/LocalizationContext"
import {
    AIAgentOpenApiToolSchema,
    type AIAgentOpenApiToolModel,
} from "../../../Schemas/AIAgent/AIAgentOpenApiToolSchema"

interface AIAgentOpenApiToolDialogProps {
    agentName: string
    data?: AIAgentOpenApiToolModel
    onClose: () => void
    onConfirm: (tool: AIAgentOpenApiToolModel) => void
}

export default function AIAgentOpenApiToolDialog(props: AIAgentOpenApiToolDialogProps) {
    const localizationContext = useLocalizationContext()
    const [form, setForm] = useState<AIAgentOpenApiToolModel>({
        ...props.data,
        id: props.data?.id ?? uuidv4(),
        agentName: props.data?.agentName ?? props.agentName,
        title: props.data?.title ?? "",
        description: props.data?.description ?? "",
        openApiUrl: props.data?.openApiUrl ?? "",
        authenticationType: props.data?.authenticationType ?? "None",
        apiKeyHeaderName: props.data?.apiKeyHeaderName ?? "x-api-key",
        authenticationSecret: "",
        createdAt: props.data?.createdAt ?? new Date().toISOString(),
    })
    const schemaValid = AIAgentOpenApiToolSchema.safeParse(form).success
    const canKeepSecret = props.data !== undefined
        && props.data.authenticationType === form.authenticationType
        && (form.authenticationType !== "ApiKey" || props.data.apiKeyHeaderName === form.apiKeyHeaderName)
    const secretValid = form.authenticationType === "None"
        || !!form.authenticationSecret?.trim()
        || canKeepSecret

    return (
        <Dialog open onClose={props.onClose} fullWidth maxWidth="sm">
            <DialogTitle>
                {localizationContext.t[props.data ? "updateOpenApiToolDialogTitle" : "createOpenApiToolDialogTitle"]}
            </DialogTitle>
            <DialogContent
                style={{
                    display: "flex",
                    flexDirection: "column",
                    gap: "0.5em",
                    marginTop: 8,
                }}
            >
                <TextField
                    label={localizationContext.t["title"]}
                    value={form.title}
                    onChange={event => setForm(current => ({ ...current, title: event.target.value }))}
                    fullWidth
                    margin="dense"
                    required
                />
                <TextField
                    label={localizationContext.t["description"]}
                    value={form.description}
                    onChange={event => setForm(current => ({ ...current, description: event.target.value }))}
                    fullWidth
                    margin="dense"
                    multiline
                    minRows={2}
                    required
                />
                <TextField
                    label={localizationContext.t["openApiUrl"]}
                    value={form.openApiUrl}
                    onChange={event => setForm(current => ({ ...current, openApiUrl: event.target.value }))}
                    fullWidth
                    margin="dense"
                    required
                    placeholder="https://api.example.com/openapi.json"
                />
                <FormControl fullWidth margin="dense">
                    <InputLabel>{localizationContext.t["authentication"]}</InputLabel>
                    <Select
                        label={localizationContext.t["authentication"]}
                        value={form.authenticationType}
                        onChange={event => setForm(current => ({
                            ...current,
                            authenticationType: event.target.value as AIAgentOpenApiToolModel["authenticationType"],
                            apiKeyHeaderName: event.target.value === "ApiKey"
                                ? current.apiKeyHeaderName || "x-api-key"
                                : undefined,
                        }))}
                    >
                        <MenuItem value="None">{localizationContext.t["noAuthentication"]}</MenuItem>
                        <MenuItem value="ApiKey">{localizationContext.t["apiKey"]}</MenuItem>
                        <MenuItem value="Bearer">{localizationContext.t["bearerToken"]}</MenuItem>
                    </Select>
                </FormControl>
                {form.authenticationType === "ApiKey" && (
                    <TextField
                        label={localizationContext.t["apiKeyHeaderName"]}
                        value={form.apiKeyHeaderName ?? ""}
                        onChange={event => setForm(current => ({ ...current, apiKeyHeaderName: event.target.value }))}
                        fullWidth
                        margin="dense"
                        required
                    />
                )}
                {form.authenticationType !== "None" && (
                    <TextField
                        label={localizationContext.t[form.authenticationType === "Bearer" ? "bearerToken" : "apiKey"]}
                        value={form.authenticationSecret ?? ""}
                        onChange={event => setForm(current => ({ ...current, authenticationSecret: event.target.value }))}
                        type="password"
                        autoComplete="new-password"
                        fullWidth
                        margin="dense"
                        required={!canKeepSecret}
                        helperText={canKeepSecret ? localizationContext.t["blankSecretPreservesExisting"] : undefined}
                    />
                )}
            </DialogContent>
            <DialogActions>
                <Button startIcon={<LuX />} onClick={props.onClose} variant="outlined">
                    {localizationContext.t["cancel"]}
                </Button>
                <Button
                    variant="contained"
                    startIcon={<LuSave />}
                    disabled={!schemaValid || !secretValid}
                    onClick={() => props.onConfirm(form)}
                >
                    {localizationContext.t[props.data ? "update" : "save"]}
                </Button>
            </DialogActions>
        </Dialog>
    )
}
