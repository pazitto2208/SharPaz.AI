import { useState } from "react"
import { Button, Chip, Typography } from "@mui/material"
import Accordion from "@mui/material/Accordion"
import AccordionDetails from "@mui/material/AccordionDetails"
import AccordionSummary from "@mui/material/AccordionSummary"
import { LuChevronDown, LuPencil, LuPlus, LuTrash } from "react-icons/lu"
import { useAIAgentApisContext } from "../../Contexts/AIAgent/AIAgentApisContext"
import { useLocalizationContext } from "../../Contexts/Localization/LocalizationContext"
import type { AIAgentApiModel } from "../../Schemas/AIAgent/AIAgentApiSchema"
import AIAgentApiDialog from "../../Components/Dialogs/AIAgent/AIAgentApiDialog"
import ConfirmationDialog from "../../Components/Dialogs/Confirmation/ConfirmationDialog"

export default function AIAgentApisPage() {
    const localizationContext = useLocalizationContext()
    const aiAgentApisContext = useAIAgentApisContext()
    const [dialogOpen, setDialogOpen] = useState(false)
    const [selectedApi, setSelectedApi] = useState<AIAgentApiModel | undefined>(undefined)
    const [apiToDelete, setApiToDelete] = useState<AIAgentApiModel | undefined>(undefined)
    const [apiToSave, setApiToSave] = useState<{ api: AIAgentApiModel, type: "update" | "create" } | undefined>(undefined)

    const handleApiDialogConfirm = (api: AIAgentApiModel, type: "update" | "create") => {
        setDialogOpen(false)
        setSelectedApi(undefined)
        if (type === "update") {
            aiAgentApisContext.update(api)
        } else {
            aiAgentApisContext.create(api)
        }
        setApiToSave(undefined)
    }

    return (
        <>
            <div
                style={{
                    display: "flex",
                    flexDirection: "column",
                    gap: "2em",
                    padding: "1em",
                    overflow: "auto",
                }}
            >
                <div
                    style={{
                        display: "flex",
                        flexDirection: "column",
                        gap: "1em",
                    }}
                >
                    <Typography variant="h3">
                        {localizationContext.t["aiAgentApisPageTitle"]}
                    </Typography>
                    <Typography variant="body1">
                        {localizationContext.t["aiAgentApisPageSubtitle"]}
                    </Typography>
                </div>

                <div
                    style={{
                        display: "flex",
                        alignItems: "center",
                        gap: "0.5em",
                    }}
                >
                    <Typography variant="h5">
                        {localizationContext.t["apis"]} ({aiAgentApisContext.apis.length})
                    </Typography>
                    <Button
                        loading={aiAgentApisContext.loading}
                        startIcon={<LuPlus />}
                        variant="contained"
                        onClick={() => {
                            setDialogOpen(true)
                            setSelectedApi(undefined)
                        }}
                    >
                        {localizationContext.t["add"]}
                    </Button>
                </div>

                <div>
                    {aiAgentApisContext.apis.map(api => (
                        <Accordion key={api.id}>
                            <AccordionSummary expandIcon={<LuChevronDown />}>
                                <div
                                    style={{
                                        display: "flex",
                                        alignItems: "center",
                                        gap: "0.5em",
                                    }}
                                >
                                    <Typography>{api.name}</Typography>
                                </div>
                            </AccordionSummary>
                            <AccordionDetails>
                                <div
                                    style={{
                                        display: "flex",
                                        flexDirection: "column",
                                        gap: "1em",
                                    }}
                                >
                                    <Typography variant="body2" color="text.secondary" component={'div'}>
                                        {localizationContext.t["apiType"]}: <Chip label={api.apiType} size="small" />
                                    </Typography>
                                    {api.endpoint?.trim() && (
                                        <Typography variant="body2" color="text.secondary">
                                            {localizationContext.t["endpoint"]}: {api.endpoint}
                                        </Typography>
                                    )}
                                    <div
                                        style={{
                                            display: "flex",
                                            alignItems: "center",
                                            justifyContent: "flex-end",
                                            gap: "0.5em",
                                        }}
                                    >
                                        <Button
                                            loading={aiAgentApisContext.loading}
                                            startIcon={<LuTrash />}
                                            onClick={() => setApiToDelete(api)}
                                            variant="contained"
                                            color="error"
                                        >
                                            {localizationContext.t["delete"]}
                                        </Button>
                                        <Button
                                            loading={aiAgentApisContext.loading}
                                            startIcon={<LuPencil />}
                                            onClick={() => {
                                                setSelectedApi(api)
                                                setDialogOpen(true)
                                            }}
                                            variant="contained"
                                        >
                                            {localizationContext.t["edit"]}
                                        </Button>
                                    </div>
                                </div>
                            </AccordionDetails>
                        </Accordion>
                    ))}
                </div>
            </div>

            {dialogOpen && (
                <AIAgentApiDialog
                    data={selectedApi}
                    onClose={() => {
                        setDialogOpen(false)
                        setSelectedApi(undefined)
                    }}
                    onConfirm={(api, type) => setApiToSave({ api, type })}
                />
            )}

            {apiToDelete && (
                <ConfirmationDialog
                    title={localizationContext.t["deleteApiDialogTitle"]}
                    description={localizationContext.t["deleteApiDialogDescription"]}
                    onClose={() => setApiToDelete(undefined)}
                    onConfirm={() => {
                        aiAgentApisContext.remove(apiToDelete.id)
                        setApiToDelete(undefined)
                    }}
                />
            )}

            {apiToSave && (
                <ConfirmationDialog
                    title={localizationContext.t[apiToSave.type === "create" ? "createApiDialogTitle" : "updateApiDialogTitle"]}
                    description={localizationContext.t[apiToSave.type === "create" ? "createApiDialogDescription" : "updateApiDialogDescription"]}
                    onClose={() => setApiToSave(undefined)}
                    onConfirm={() => handleApiDialogConfirm(apiToSave.api, apiToSave.type)}
                />
            )}
        </>
    )
}
