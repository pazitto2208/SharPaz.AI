import { useState } from "react"
import { Button, Typography } from "@mui/material"
import { LuArrowLeft, LuTrash } from "react-icons/lu"
import { Navigate, useNavigate, useParams } from "react-router-dom"
import ConfirmationDialog from "../../Components/Dialogs/Confirmation/ConfirmationDialog"
import AISearchIndexingTable from "../../Components/Tables/AISearchIndexingTable"
import { AISearchDocumentProvider, useAISearchDocumentContext } from "../../Contexts/AISearch/AISearchDocumentContext"
import { useLocalizationContext } from "../../Contexts/Localization/LocalizationContext"

export default function AISearchDocumentPage() {
    const { searchId, documentId } = useParams<{ searchId: string; documentId: string }>()
    if (!searchId || !documentId) return <Navigate to="/ai-searches" replace />

    return (
        <AISearchDocumentProvider searchId={searchId} documentId={documentId}>
            <AISearchDocumentDetailsPage />
        </AISearchDocumentProvider>
    )
}

function AISearchDocumentDetailsPage() {
    const { searchId } = useParams<{ searchId: string }>()
    const navigate = useNavigate()
    const localizationContext = useLocalizationContext()
    const documentContext = useAISearchDocumentContext()
    const [deleteDialogOpen, setDeleteDialogOpen] = useState(false)

    if (!searchId) return <Navigate to="/ai-searches" replace />

    const documentName = documentContext.indexings[0]?.documentName

    const handleDelete = async () => {
        const deleted = await documentContext.remove()
        if (!deleted) return
        navigate(`/ai-searches/${searchId}`)
    }

    return (
        <div style={{ display: "flex", flexDirection: "column", gap: "2em", padding: "1em", overflow: "auto" }}>
            <div style={{ display: "flex", flexDirection: "column", gap: "1em" }}>
                <Button
                    startIcon={<LuArrowLeft />}
                    variant="outlined"
                    onClick={() => navigate(`/ai-searches/${searchId}`)}
                    style={{ alignSelf: "flex-start" }}
                >
                    {localizationContext.t["backToSearch"]}
                </Button>
                <Typography variant="h3">
                    {documentName ?? localizationContext.t["documentDetails"]}
                </Typography>
                <Button
                    color="error"
                    startIcon={<LuTrash />}
                    variant="contained"
                    disabled={documentContext.loading}
                    onClick={() => setDeleteDialogOpen(true)}
                    style={{ alignSelf: "flex-start" }}
                >
                    {localizationContext.t["deleteDocument"]}
                </Button>
            </div>

            <section style={{ display: "flex", flexDirection: "column", gap: "1em" }}>
                <Typography variant="h5">{localizationContext.t["documentIndexingStatuses"]}</Typography>
                <AISearchIndexingTable
                    indexings={documentContext.indexings}
                    loading={documentContext.loading}
                />
            </section>

            {deleteDialogOpen && (
                <ConfirmationDialog
                    title={localizationContext.t["deleteDocumentDialogTitle"]}
                    description={localizationContext.t["deleteDocumentDialogDescription"].replace(
                        "{filename}",
                        documentName ?? localizationContext.t["documentDetails"],
                    )}
                    onClose={() => setDeleteDialogOpen(false)}
                    onConfirm={() => void handleDelete()}
                />
            )}
        </div>
    )
}
