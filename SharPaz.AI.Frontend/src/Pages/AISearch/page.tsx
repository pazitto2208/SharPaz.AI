import { useEffect, useState, type ChangeEvent } from "react"
import { Alert, Button, Card, CardContent, Chip, FormControl, InputLabel, MenuItem, Select, TextField, Typography } from "@mui/material"
import Accordion from "@mui/material/Accordion"
import AccordionDetails from "@mui/material/AccordionDetails"
import AccordionSummary from "@mui/material/AccordionSummary"
import { LuChevronDown, LuDatabase, LuPencil, LuSearch, LuTrash, LuUpload } from "react-icons/lu"
import { Navigate, useNavigate, useParams } from "react-router-dom"
import { useAISearchApisContext } from "../../Contexts/AISearch/AISearchApisContext"
import { useAISearchesContext } from "../../Contexts/AISearch/AISearchesContext"
import { useLocalizationContext } from "../../Contexts/Localization/LocalizationContext"
import { AISearchTypeSchema, type AISearchModel, type AISearchResultModel, type AISearchTypeModel } from "../../Schemas/AISearch/AISearchSchema"
import ConfirmationDialog from "../../Components/Dialogs/Confirmation/ConfirmationDialog"
import AISearchDialog from "../../Components/Dialogs/AISearch/AISearchDialog"
import AISearchIndexingTable from "../../Components/Tables/AISearchIndexingTable"
import { useAISearchIndexingsContext } from "../../Contexts/AISearch/AISearchIndexingsContext"

export default function AISearchPage() {
    const { searchId } = useParams<{ searchId: string }>()
    const navigate = useNavigate()
    const localizationContext = useLocalizationContext()
    const searchesContext = useAISearchesContext()
    const apisContext = useAISearchApisContext()
    const search = searchesContext.searches.find(item => item.id === searchId)
    const api = apisContext.apis.find(item => item.id === search?.aiSearchApiId)
    const [queryText, setQueryText] = useState("")
    const [top, setTop] = useState(5)
    const [searchType, setSearchType] = useState<AISearchTypeModel>("Vector")
    const [results, setResults] = useState<AISearchResultModel[]>([])
    const [editDialogOpen, setEditDialogOpen] = useState(false)
    const [searchToSave, setSearchToSave] = useState<AISearchModel | undefined>()
    const [confirmSaveOpen, setConfirmSaveOpen] = useState(false)
    const [deleteSearchDialogOpen, setDeleteSearchDialogOpen] = useState(false)
    const indexingsContext = useAISearchIndexingsContext()

    useEffect(() => {
        if (searchId) void indexingsContext.getAllLatest(searchId)
    }, [searchId])

    if (!searchId) return <Navigate to={'/ai-searches'} />

    if (!search) {
        return (
            <div
                style={{
                    display: 'flex',
                    flexDirection: 'column',
                    alignItems: 'center',
                    justifyContent: 'center',
                    flex: 1,
                    gap: '1em',
                    padding: "1em"
                }}
            >
                <Alert severity="warning">{localizationContext.t["searchNotFound"]}</Alert>
                <Button
                    variant="contained"
                    startIcon={<LuDatabase />}
                    onClick={() => navigate("/ai-searches")}
                >
                    {localizationContext.t["goToSearchesPage"]}
                </Button>
            </div>
        )
    }

    const handleQuery = async () => {
        if (!queryText.trim()) return
        setResults(await searchesContext.query(searchId, queryText, top, searchType))
    }

    const handleFileChange = async (event: ChangeEvent<HTMLInputElement>) => {
        const input = event.currentTarget
        const selectedFile = input.files?.[0]
        input.value = ""
        if (selectedFile) {
            await searchesContext.uploadDocument(searchId, selectedFile)
            await indexingsContext.getAllLatest(searchId)
        }
    }

    const handleDeleteSearch = () => {
        void searchesContext.remove(search.id)
        setDeleteSearchDialogOpen(false)
        navigate("/ai-searches")
    }

    return (
        <div style={{ display: "flex", flexDirection: "column", gap: "2em", padding: "1em", overflow: "auto" }}>
            <div style={{ display: "flex", flexDirection: "column", gap: "1em" }}>
                <Typography variant="h3">{search.name}</Typography>
                {search.description && <Typography variant="body1">{search.description}</Typography>}
                <div style={{ display: "flex", gap: "0.5em", flexWrap: "wrap" }}>
                    <Chip label={`${localizationContext.t["embeddingDimensions"]}: ${search.vectorDimensions}`} />
                    <Chip label={`${localizationContext.t["api"]}: ${api?.name ?? localizationContext.t["unknownApi"]}`} />
                </div>
                <div style={{ display: "flex", gap: "0.5em", flexWrap: "wrap" }}>
                    <Button
                        startIcon={<LuPencil />}
                        variant="contained"
                        disabled={searchesContext.loading}
                        onClick={() => setEditDialogOpen(true)}
                    >
                        {localizationContext.t["edit"]}
                    </Button>
                    <Button
                        component="label"
                        startIcon={<LuUpload />}
                        variant="contained"
                        disabled={searchesContext.loading}
                    >
                        {localizationContext.t["upload"]}
                        <input
                            type="file"
                            hidden
                            onChange={handleFileChange}
                        />
                    </Button>
                    <Button
                        color="error"
                        startIcon={<LuTrash />}
                        variant="contained"
                        disabled={searchesContext.loading}
                        onClick={() => setDeleteSearchDialogOpen(true)}
                    >
                        {localizationContext.t["delete"]}
                    </Button>
                </div>
            </div>

            <section style={{ display: "flex", flexDirection: "column", gap: "1em" }}>
                <Typography variant="h5">{localizationContext.t["documentIndexingStatuses"]}</Typography>
                <AISearchIndexingTable
                    indexings={indexingsContext.indexings}
                    loading={indexingsContext.loading}
                    onDocumentClick={documentId => navigate(`/ai-searches/${searchId}/documents/${documentId}`)}
                />
            </section>

            <section style={{ display: "flex", flexDirection: "column", gap: "1em" }}>
                <Card variant="outlined">
                    <CardContent>
                        <div style={{ display: "flex", flexDirection: "column", gap: "1em" }}>
                            <TextField
                                label={localizationContext.t["searchQuery"]}
                                value={queryText}
                                onChange={event => setQueryText(event.target.value)}
                                fullWidth
                                multiline
                                minRows={2}
                            />
                            <div style={{ display: "flex", gap: "1em", flexWrap: "wrap" }}>
                                <FormControl >
                                    <InputLabel id="search-type-label">{localizationContext.t["searchType"]}</InputLabel>
                                    <Select
                                        labelId="search-type-label"
                                        label={localizationContext.t["searchType"]}
                                        value={searchType}
                                        onChange={event => setSearchType(AISearchTypeSchema.parse(event.target.value))}
                                    >
                                        {AISearchTypeSchema.options.map(type => (
                                            <MenuItem key={type} value={type}>{localizationContext.t[`searchType${type}`]}</MenuItem>
                                        ))}
                                    </Select>
                                </FormControl>
                                <TextField
                                    label={localizationContext.t["resultCount"]}
                                    type="number"
                                    value={top}
                                    onChange={event => setTop(Number(event.target.value))}
                                    slotProps={{ htmlInput: { min: 1, step: 1 } }}
                                />
                                <Button
                                    startIcon={<LuSearch />}
                                    variant="contained"
                                    disabled={searchesContext.loading || !queryText.trim() || top < 1}
                                    onClick={handleQuery}
                                >
                                    {localizationContext.t["search"]}
                                </Button>
                            </div>
                        </div>
                    </CardContent>
                </Card>
                {!!results.length && (
                    <div>
                        {results.map(result => (
                            <Accordion key={result.document.id}>
                                <AccordionSummary expandIcon={<LuChevronDown />}>
                                    <div style={{ display: "flex", alignItems: "center", gap: "0.5em", flexWrap: "wrap" }}>
                                        <Typography variant="subtitle1">{result.document.name}</Typography>
                                        <Chip size="small" label={`${localizationContext.t["score"]}: ${result.score.toFixed(3)}`} />
                                        {result.document.pageNumber != null && (
                                            <Chip size="small" label={`${localizationContext.t["page"]}: ${result.document.pageNumber}`} />
                                        )}
                                    </div>
                                </AccordionSummary>
                                <AccordionDetails>
                                    <Typography variant="body2" sx={{ whiteSpace: "pre-wrap" }}>
                                        {result.document.content}
                                    </Typography>
                                </AccordionDetails>
                            </Accordion>
                        ))}
                    </div>
                )}
            </section>

            {editDialogOpen && (
                <AISearchDialog
                    data={search}
                    onClose={() => setEditDialogOpen(false)}
                    onConfirm={updatedSearch => {
                        setSearchToSave(updatedSearch)
                        setEditDialogOpen(false)
                        setConfirmSaveOpen(true)
                    }}
                />
            )}

            {confirmSaveOpen && searchToSave && (
                <ConfirmationDialog
                    title={localizationContext.t["updateSearchDialogTitle"]}
                    description={localizationContext.t["updateSearchDialogDescription"]}
                    onClose={() => {
                        setConfirmSaveOpen(false)
                        setSearchToSave(undefined)
                    }}
                    onConfirm={() => {
                        void searchesContext.update(searchToSave)
                        setConfirmSaveOpen(false)
                        setSearchToSave(undefined)
                    }}
                />
            )}

            {deleteSearchDialogOpen && (
                <ConfirmationDialog
                    title={localizationContext.t["deleteSearchDialogTitle"]}
                    description={localizationContext.t["deleteSearchDialogDescription"]}
                    onClose={() => setDeleteSearchDialogOpen(false)}
                    onConfirm={handleDeleteSearch}
                />
            )}
        </div>
    )
}
