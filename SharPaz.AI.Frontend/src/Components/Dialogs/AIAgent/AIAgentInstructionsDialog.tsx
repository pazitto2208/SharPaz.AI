import {
    Dialog,
    DialogTitle,
    DialogContent,
    DialogActions,
    TextField,
    FormControlLabel,
    Switch,
    Button,
    useTheme,
} from "@mui/material"
import { useState } from "react"
import { v4 as uuidv4 } from "uuid"
import { LuRefreshCw, LuSave, LuX } from "react-icons/lu"
import { useLocalizationContext } from "../../../Contexts/Localization/LocalizationContext"
import {
    AIAgentInstructionsSchema,
    type AIAgentInstructionsModel,
} from "../../../Schemas/AIAgent/AIAgentInstructionsSchema"

interface AIAgentInstructionsDialogProps {
    agentName: string
    data?: AIAgentInstructionsModel
    onClose: () => void
    onConfirm: (data: AIAgentInstructionsModel, type: "update" | "create") => void
}

export default function AIAgentInstructionsDialog(props: AIAgentInstructionsDialogProps) {
    const localizationContext = useLocalizationContext()
    const theme = useTheme()
    const [form, setForm] = useState<AIAgentInstructionsModel>(props.data ?? {
        id: uuidv4(),
        agentName: props.agentName,
        isActive: true,
        createdAt: new Date().toISOString(),
        name: "",
        text: "",
    })
    const isFormValid = AIAgentInstructionsSchema.safeParse(form).success

    const handleChange = (field: keyof AIAgentInstructionsModel, value: any) => {
        setForm(prev => ({
            ...prev,
            [field]: value === "" ? undefined : value,
        }))
    }

    const handleConfirm = (type: "update" | "create") => {
        if (isFormValid) {
            if (type === "update") {
                props.onConfirm(form as AIAgentInstructionsModel, type)
            } else {
                const data = {
                    ...form,
                    id: uuidv4(),
                    createdAt: new Date().toISOString(),
                }
                props.onConfirm(data as AIAgentInstructionsModel, type)
            }
        }
    }

    const handleClose = () => {
        props.onClose()
    }

    return (
        <Dialog open onClose={handleClose} fullScreen>
            <DialogTitle>
                {localizationContext.t['instructions']}
            </DialogTitle>
            <DialogContent
                style={{
                    display: "flex",
                    flexDirection: "column",
                    gap: "1em",
                    marginTop: 8
                }}
            >
                <TextField
                    label={localizationContext.t['name']}
                    value={form.name}
                    onChange={(e) => handleChange('name', e.target.value)}
                    fullWidth
                    margin="dense"
                />
                <FormControlLabel
                    control={
                        <Switch
                            checked={form.isActive}
                            onChange={(e) => handleChange('isActive', e.target.checked)}
                        />
                    }
                    label={localizationContext.t['active']}
                />
                <textarea
                    autoComplete="none"
                    style={{
                        border: `1px solid ${theme.palette.divider}`,
                        padding: '0.5em',
                        borderRadius: '1em',
                        height: '100%',
                        width: '100%',
                        resize: 'none',
                        outline: 'none',
                        boxShadow: 'none',
                        background: theme.palette.background.paper,
                        color: theme.palette.text.primary,
                    }}
                    value={form.text}
                    onChange={(e) => handleChange('text', e.target.value)}
                />
            </DialogContent>
            <DialogActions>
                <Button
                    startIcon={<LuX />}
                    onClick={props.onClose}
                    variant="outlined"
                >
                    {localizationContext.t['cancel']}
                </Button>
                {props.data && (
                    <Button
                        variant="contained"
                        startIcon={<LuRefreshCw />}
                        onClick={() => handleConfirm("update")}
                        disabled={!isFormValid}
                    >
                        {localizationContext.t['update']}
                    </Button>
                )}
                <Button
                    variant="contained"
                    startIcon={<LuSave />}
                    onClick={() => handleConfirm("create")}
                    disabled={!isFormValid || (props.data?.name.trim() === form.name?.trim())}
                >
                    {localizationContext.t['save']}
                </Button>
            </DialogActions>
        </Dialog>
    )
}