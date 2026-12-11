import { useState } from "react"
import { Button, Dialog, DialogActions, DialogContent, DialogTitle, FormControl, InputLabel, MenuItem, Select, TextField } from "@mui/material"
import { LuSave, LuX } from "react-icons/lu"
import { v4 as uuidv4 } from "uuid"
import { useLocalizationContext } from "../../../Contexts/Localization/LocalizationContext"
import { useAISearchApisContext } from "../../../Contexts/AISearch/AISearchApisContext"
import { AISearchIndexNameSchema, AISearchSchema, type AISearchModel } from "../../../Schemas/AISearch/AISearchSchema"

interface IProps {
    data?: AISearchModel
    onClose: () => void
    onConfirm: (data: AISearchModel, type: "update" | "create") => void
}

export default function AISearchDialog({ data, onClose, onConfirm }: IProps) {
    const localizationContext = useLocalizationContext()
    const apisContext = useAISearchApisContext()
    const [form, setForm] = useState<AISearchModel>(data ?? {
        id: uuidv4(),
        name: "",
        aiSearchApiId: apisContext.apis[0]?.id ?? "",
        description: null,
        vectorDimensions: 1536,
        createdAt: new Date().toISOString(),
    })
    const parsedForm = AISearchSchema.safeParse(form)
    const isValid = parsedForm.success
    const nameValidation = AISearchIndexNameSchema.safeParse(form.name)
    const nameHasInvalidCharacters = form.name.trim().length > 0
        && nameValidation.error?.issues.some(issue => issue.code === "invalid_format")

    const handleConfirm = () => {
        if (!parsedForm.success) return
        const value = data ? parsedForm.data : { ...parsedForm.data, id: uuidv4(), createdAt: new Date().toISOString() }
        onConfirm(value, data ? "update" : "create")
    }

    return (
        <Dialog open onClose={onClose} fullWidth>
            <DialogTitle>{localizationContext.t[data ? "updateSearchDialogTitle" : "createSearchDialogTitle"]}</DialogTitle>
            <DialogContent sx={{ display: "flex", flexDirection: "column", gap: "1em" }}>
                <TextField
                    label={localizationContext.t["name"]}
                    value={form.name}
                    onChange={event => setForm(current => ({ ...current, name: event.target.value }))}
                    fullWidth
                    required
                    error={nameHasInvalidCharacters}
                    helperText={nameHasInvalidCharacters ? localizationContext.t["aiSearchNameValidation"] : undefined}
                    slotProps={{ htmlInput: { maxLength: 50 } }}
                    margin="dense"
                />
                <TextField
                    label={localizationContext.t["description"]}
                    value={form.description ?? ""}
                    onChange={event => setForm(current => ({ ...current, description: event.target.value || null }))}
                    fullWidth
                    multiline
                    slotProps={{ htmlInput: { maxLength: 500 } }}
                />
                <FormControl fullWidth required>
                    <InputLabel id="search-api-label">{localizationContext.t["api"]}</InputLabel>
                    <Select
                        labelId="search-api-label"
                        label={localizationContext.t["api"]}
                        value={form.aiSearchApiId}
                        onChange={event => setForm(current => ({ ...current, aiSearchApiId: event.target.value }))}
                    >
                        {apisContext.apis.map(api => <MenuItem key={api.id} value={api.id}>{api.name}</MenuItem>)}
                    </Select>
                </FormControl>
                <TextField
                    label={localizationContext.t["embeddingDimensions"]}
                    type="number"
                    value={form.vectorDimensions}
                    onChange={event => setForm(current => ({ ...current, vectorDimensions: Number(event.target.value) }))}
                    slotProps={{ htmlInput: { min: 1, step: 1 } }}
                    fullWidth
                    required
                    disabled={!!data}
                />
            </DialogContent>
            <DialogActions>
                <Button startIcon={<LuX />} onClick={onClose} variant="outlined">{localizationContext.t["cancel"]}</Button>
                <Button variant="contained" startIcon={<LuSave />} onClick={handleConfirm} disabled={!isValid}>
                    {localizationContext.t[data ? "update" : "save"]}
                </Button>
            </DialogActions>
        </Dialog>
    )
}
