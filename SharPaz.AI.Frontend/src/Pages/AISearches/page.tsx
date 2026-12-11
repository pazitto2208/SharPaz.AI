import { useState } from "react"
import { Button, Typography } from "@mui/material"
import { LuCode, LuPencil, LuPlus, LuTrash } from "react-icons/lu"
import { useNavigate } from "react-router-dom"
import { useAISearchApisContext } from "../../Contexts/AISearch/AISearchApisContext"
import { useAISearchesContext } from "../../Contexts/AISearch/AISearchesContext"
import { useLocalizationContext } from "../../Contexts/Localization/LocalizationContext"
import AISearchCard from "../../Components/Cards/AISearchCard"
import AISearchDialog from "../../Components/Dialogs/AISearch/AISearchDialog"
import ConfirmationDialog from "../../Components/Dialogs/Confirmation/ConfirmationDialog"
import type { AISearchModel } from "../../Schemas/AISearch/AISearchSchema"

export default function AISearchesPage() {
    const localizationContext = useLocalizationContext()
    const searchesContext = useAISearchesContext()
    const apisContext = useAISearchApisContext()
    const navigate = useNavigate()
    const [dialogOpen, setDialogOpen] = useState(false)
    const [selectedSearch, setSelectedSearch] = useState<AISearchModel | undefined>()
    const [searchToDelete, setSearchToDelete] = useState<AISearchModel | undefined>()
    const [searchToSave, setSearchToSave] = useState<{ search: AISearchModel, type: "update" | "create" }>()

    const handleConfirm = (search: AISearchModel, type: "update" | "create") => {
        setDialogOpen(false)
        setSelectedSearch(undefined)
        if (type === "update") void searchesContext.update(search)
        else void searchesContext.create(search)
        setSearchToSave(undefined)
    }

    return (
        <>
            <div style={{ display: "flex", flexDirection: "column", gap: "2em", padding: "1em", overflow: "auto" }}>
                <div style={{ display: "flex", flexDirection: "column", gap: "1em" }}>
                    <Typography variant="h3">{localizationContext.t["aiSearchesPageTitle"]}</Typography>
                    <Typography variant="body1">{localizationContext.t["aiSearchesPageSubtitle"]}</Typography>
                </div>

                <div style={{ display: "flex", alignItems: "center", gap: "0.5em", flexWrap: "wrap" }}>
                    <Typography variant="h5">{localizationContext.t["searches"]} ({searchesContext.searches.length})</Typography>
                    <Button
                        startIcon={<LuPlus />}
                        variant="contained"
                        disabled={!apisContext.apis.length || searchesContext.loading}
                        onClick={() => {
                            setSelectedSearch(undefined)
                            setDialogOpen(true)
                        }}
                    >
                        {localizationContext.t["add"]}
                    </Button>
                    <Button
                        startIcon={<LuCode />}
                        variant="contained"
                        onClick={() => navigate("/ai-searches/apis")}
                    >
                        {localizationContext.t["searchApisPageTitle"]}
                    </Button>
                </div>

                {!apisContext.apis.length && (
                    <Typography color="text.secondary">{localizationContext.t["noSearchApisAvailable"]}</Typography>
                )}

                <div style={{ display: "grid", gridTemplateColumns: "repeat(auto-fill, minmax(300px, 1fr))", gap: "1em" }}>
                    {searchesContext.searches.map(search => (
                        <div key={search.id} style={{ display: "flex", flexDirection: "column", gap: "0.5em" }}>
                            <AISearchCard
                                search={search}
                                apiName={apisContext.apis.find(api => api.id === search.aiSearchApiId)?.name ?? localizationContext.t["unknownApi"]}
                                onClick={() => navigate(search.id)}
                            />
                        </div>
                    ))}
                </div>
            </div>

            {dialogOpen && (
                <AISearchDialog
                    data={selectedSearch}
                    onClose={() => {
                        setDialogOpen(false)
                        setSelectedSearch(undefined)
                    }}
                    onConfirm={(search, type) => setSearchToSave({ search, type })}
                />
            )}

            {searchToDelete && (
                <ConfirmationDialog
                    title={localizationContext.t["deleteSearchDialogTitle"]}
                    description={localizationContext.t["deleteSearchDialogDescription"]}
                    onClose={() => setSearchToDelete(undefined)}
                    onConfirm={() => {
                        void searchesContext.remove(searchToDelete.id)
                        setSearchToDelete(undefined)
                    }}
                />
            )}

            {searchToSave && (
                <ConfirmationDialog
                    title={localizationContext.t[searchToSave.type === "create" ? "createSearchDialogTitle" : "updateSearchDialogTitle"]}
                    description={localizationContext.t[searchToSave.type === "create" ? "createSearchDialogDescription" : "updateSearchDialogDescription"]}
                    onClose={() => setSearchToSave(undefined)}
                    onConfirm={() => handleConfirm(searchToSave.search, searchToSave.type)}
                />
            )}
        </>
    )
}
