import { useState } from "react"
import { Button, Chip, Typography } from "@mui/material"
import Accordion from "@mui/material/Accordion"
import AccordionDetails from "@mui/material/AccordionDetails"
import AccordionSummary from "@mui/material/AccordionSummary"
import { LuChevronDown, LuPencil, LuPlus, LuTrash } from "react-icons/lu"
import { useAISearchApisContext } from "../../Contexts/AISearch/AISearchApisContext"
import { useLocalizationContext } from "../../Contexts/Localization/LocalizationContext"
import type { AISearchApiModel } from "../../Schemas/AISearch/AISearchSchema"
import AISearchApiDialog from "../../Components/Dialogs/AISearch/AISearchApiDialog"
import ConfirmationDialog from "../../Components/Dialogs/Confirmation/ConfirmationDialog"

export default function AISearchApisPage() {
    const localizationContext = useLocalizationContext()
    const apisContext = useAISearchApisContext()
    const [dialogOpen, setDialogOpen] = useState(false)
    const [selectedApi, setSelectedApi] = useState<AISearchApiModel | undefined>()
    const [apiToDelete, setApiToDelete] = useState<AISearchApiModel | undefined>()
    const [apiToSave, setApiToSave] = useState<{ api: AISearchApiModel, type: "update" | "create" }>()

    const handleConfirm = (api: AISearchApiModel, type: "update" | "create") => {
        setDialogOpen(false)
        setSelectedApi(undefined)
        if (type === "update") {
            void apisContext.update(api)
        } else {
            void apisContext.create(api)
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
                        {localizationContext.t["searchApisPageTitle"]}
                    </Typography>
                    <Typography variant="body1">
                        {localizationContext.t["searchApisPageSubtitle"]}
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
                        {localizationContext.t["searchApis"]} ({apisContext.apis.length})
                    </Typography>
                    <Button
                        loading={apisContext.loading}
                        startIcon={<LuPlus />}
                        variant="contained"
                        onClick={() => {
                            setSelectedApi(undefined)
                            setDialogOpen(true)
                        }}
                    >
                        {localizationContext.t["add"]}
                    </Button>
                </div>

                <div>
                    {apisContext.apis.map(api => (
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
                                            loading={apisContext.loading}
                                            startIcon={<LuTrash />}
                                            onClick={() => setApiToDelete(api)}
                                            variant="contained"
                                            color="error"
                                        >
                                            {localizationContext.t["delete"]}
                                        </Button>
                                        <Button
                                            loading={apisContext.loading}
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
                <AISearchApiDialog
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
                    title={localizationContext.t["deleteSearchApiDialogTitle"]}
                    description={localizationContext.t["deleteSearchApiDialogDescription"]}
                    onClose={() => setApiToDelete(undefined)}
                    onConfirm={() => {
                        void apisContext.remove(apiToDelete.id)
                        setApiToDelete(undefined)
                    }}
                />
            )}

            {apiToSave && (
                <ConfirmationDialog
                    title={localizationContext.t[apiToSave.type === "create" ? "createSearchApiDialogTitle" : "updateSearchApiDialogTitle"]}
                    description={localizationContext.t[apiToSave.type === "create" ? "createSearchApiDialogDescription" : "updateSearchApiDialogDescription"]}
                    onClose={() => setApiToSave(undefined)}
                    onConfirm={() => handleConfirm(apiToSave.api, apiToSave.type)}
                />
            )}
        </>
    )
}
