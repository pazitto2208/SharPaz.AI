import { Chip, CircularProgress, Paper, Table, TableBody, TableCell, TableContainer, TableHead, TableRow } from "@mui/material"
import { useLocalizationContext } from "../../Contexts/Localization/LocalizationContext"
import type { AISearchIndexingModel } from "../../Schemas/AISearch/AISearchIndexingSchema"

interface IProps {
    indexings: AISearchIndexingModel[]
    loading: boolean
    onDocumentClick?: (documentId: string) => void
}

export default function AISearchIndexingTable({ indexings, loading, onDocumentClick }: IProps) {
    const localizationContext = useLocalizationContext()

    return (
        <TableContainer component={Paper} variant="outlined" style={{ maxHeight: "300px" }}>
            <Table stickyHeader size="small" aria-label={localizationContext.t["documentIndexingStatuses"]}>
                <TableHead>
                    <TableRow>
                        <TableCell sx={{ fontWeight: "bold", whiteSpace: "nowrap" }}>{localizationContext.t["name"]}</TableCell>
                        <TableCell sx={{ fontWeight: "bold", whiteSpace: "nowrap" }}>{localizationContext.t["status"]}</TableCell>
                        <TableCell sx={{ fontWeight: "bold", whiteSpace: "nowrap" }}>{localizationContext.t["pages"]}</TableCell>
                        <TableCell sx={{ fontWeight: "bold", whiteSpace: "nowrap" }}>{localizationContext.t["chunks"]}</TableCell>
                        <TableCell sx={{ fontWeight: "bold", whiteSpace: "nowrap" }}>{localizationContext.t["createdAt"]}</TableCell>
                        <TableCell sx={{ fontWeight: "bold", whiteSpace: "nowrap" }}>{localizationContext.t["error"]}</TableCell>
                    </TableRow>
                </TableHead>
                <TableBody>
                    {!loading && indexings.map(indexing => (
                        <TableRow
                            key={indexing.id}
                            hover={Boolean(onDocumentClick)}
                            onClick={() => onDocumentClick?.(indexing.documentId)}
                            sx={onDocumentClick ? { cursor: "pointer" } : undefined}
                        >
                            <TableCell>{indexing.documentName}</TableCell>
                            <TableCell>
                                <Chip
                                    size="small"
                                    color={indexing.status === "Completed" ? "success" : indexing.status === "Error" ? "error" : "info"}
                                    label={localizationContext.t[`indexingStatus${indexing.status}`]}
                                />
                            </TableCell>
                            <TableCell>{indexing.pageCount ?? "-"}</TableCell>
                            <TableCell>{indexing.chunkCount ?? "-"}</TableCell>
                            <TableCell>
                                {new Intl.DateTimeFormat(localizationContext.localization, {
                                    dateStyle: "short",
                                    timeStyle: "short",
                                }).format(new Date(indexing.createdAt))}
                            </TableCell>
                            <TableCell>{indexing.errorMessage ?? "-"}</TableCell>
                        </TableRow>
                    ))}
                    {loading ? (
                        <TableRow>
                            <TableCell colSpan={6} align="center">
                                <div style={{ display: "flex", alignItems: "center", justifyContent: "center", gap: "0.5em" }}>
                                    <CircularProgress size="1em" />
                                    {localizationContext.t["loading"]}
                                </div>
                            </TableCell>
                        </TableRow>
                    ) : indexings.length === 0 && (
                        <TableRow>
                            <TableCell colSpan={6} align="center">
                                {localizationContext.t["noDocumentIndexingStatuses"]}
                            </TableCell>
                        </TableRow>
                    )}
                </TableBody>
            </Table>
        </TableContainer>
    )
}
