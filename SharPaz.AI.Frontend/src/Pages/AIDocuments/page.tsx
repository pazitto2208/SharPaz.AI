import { useState } from "react"
import { Button, Chip, Typography } from "@mui/material"
import Accordion from "@mui/material/Accordion"
import AccordionDetails from "@mui/material/AccordionDetails"
import AccordionSummary from "@mui/material/AccordionSummary"
import { LuChevronDown, LuPencil, LuPlus, LuStar, LuTrash } from "react-icons/lu"
import { AIDocumentApisProvider, useAIDocumentApisContext } from "../../Contexts/AIDocument/AIDocumentApisContext"
import { useLocalizationContext } from "../../Contexts/Localization/LocalizationContext"
import type { AIDocumentApiModel } from "../../Schemas/AIDocument/AIDocumentApiSchema"
import AIDocumentApiDialog from "../../Components/Dialogs/AIDocument/AIDocumentApiDialog"
import ConfirmationDialog from "../../Components/Dialogs/Confirmation/ConfirmationDialog"
import LoadingPage from "../Loading/page"
import Navbar from "../../Components/Navbar/Navbar"

export default function AIDocumentsPage() {
    return (
        <AIDocumentApisProvider>
            <AIDocumentsPageContent />
        </AIDocumentApisProvider>
    )
}

function AIDocumentsPageContent() {
    const localizationContext = useLocalizationContext()
    const apisContext = useAIDocumentApisContext()
    const [dialogOpen, setDialogOpen] = useState(false)
    const [selectedApi, setSelectedApi] = useState<AIDocumentApiModel | undefined>()
    const [apiToDelete, setApiToDelete] = useState<AIDocumentApiModel | undefined>()
    const [apiToSave, setApiToSave] = useState<{ api: AIDocumentApiModel, type: "update" | "create" }>()

    if (apisContext.loading) return <LoadingPage />

    const handleConfirm = (api: AIDocumentApiModel, type: "update" | "create") => {
        setDialogOpen(false)
        setSelectedApi(undefined)
        if (type === "update") void apisContext.update(api)
        else void apisContext.create(api)
        setApiToSave(undefined)
    }

    return (
        <>
            <Navbar />
            <div style={{ display: "flex", flexDirection: "column", gap: "2em", padding: "1em", overflow: "auto" }}>
                <div style={{ display: "flex", flexDirection: "column", gap: "1em" }}>
                    <Typography variant="h3">{localizationContext.t["aiDocumentsPageTitle"]}</Typography>
                    <Typography variant="body1">{localizationContext.t["aiDocumentsPageSubtitle"]}</Typography>
                </div>

                <div style={{ display: "flex", alignItems: "center", gap: "0.5em" }}>
                    <Typography variant="h5">
                        {localizationContext.t["documentApis"]} ({apisContext.apis.length})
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
                                <div style={{ display: "flex", alignItems: "center", gap: "0.5em" }}>
                                    <Typography>{api.name}</Typography>
                                    {api.isActive && (
                                        <Chip
                                            icon={<LuStar />}
                                            label={localizationContext.t["active"]}
                                            color="primary"
                                            size="small"
                                        />
                                    )}
                                </div>
                            </AccordionSummary>
                            <AccordionDetails>
                                <div style={{ display: "flex", flexDirection: "column", gap: "1em" }}>
                                    <Typography variant="body2" color="text.secondary" component="div">
                                        {localizationContext.t["apiType"]}: <Chip label={api.apiType} size="small" />
                                    </Typography>
                                    {api.endpoint?.trim() && (
                                        <Typography variant="body2" color="text.secondary">
                                            {localizationContext.t["endpoint"]}: {api.endpoint}
                                        </Typography>
                                    )}
                                    <div style={{ display: "flex", alignItems: "center", justifyContent: "flex-end", gap: "0.5em" }}>
                                        <div style={{ display: "flex", alignItems: "center", gap: "0.5em" }}>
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
                                </div>
                            </AccordionDetails>
                        </Accordion>
                    ))}
                </div>
            </div>

            {dialogOpen && (
                <AIDocumentApiDialog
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
                    title={localizationContext.t["deleteDocumentApiDialogTitle"]}
                    description={localizationContext.t["deleteDocumentApiDialogDescription"]}
                    onClose={() => setApiToDelete(undefined)}
                    onConfirm={() => {
                        void apisContext.remove(apiToDelete.id)
                        setApiToDelete(undefined)
                    }}
                />
            )}

            {apiToSave && (
                <ConfirmationDialog
                    title={localizationContext.t[apiToSave.type === "create"
                        ? "createDocumentApiDialogTitle"
                        : "updateDocumentApiDialogTitle"]}
                    description={localizationContext.t[apiToSave.type === "create"
                        ? "createDocumentApiDialogDescription"
                        : "updateDocumentApiDialogDescription"]}
                    onClose={() => setApiToSave(undefined)}
                    onConfirm={() => handleConfirm(apiToSave.api, apiToSave.type)}
                />
            )}
        </>
    )
}
