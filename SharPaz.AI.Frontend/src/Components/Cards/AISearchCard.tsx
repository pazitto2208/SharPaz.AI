import { Chip, Typography } from "@mui/material"
import { LuDatabase } from "react-icons/lu"
import type { AISearchModel } from "../../Schemas/AISearch/AISearchSchema"
import PressableCard from "./PressableCard"

interface IProps {
    search: AISearchModel
    apiName: string
    onClick: () => void
}

export default function AISearchCard({ search, apiName, onClick }: IProps) {
    return (
        <PressableCard
            cardProps={{ variant: "outlined", style: { height: "100%" } }}
            onClick={onClick}
            style={{ display: "flex", flexDirection: "column", height: "100%", width: "100%", gap: "1em", alignItems: "flex-start" }}
        >
            <Typography variant="h6">{search.name}</Typography>
            {search.description && <Typography variant="body2" color="text.secondary">{search.description}</Typography>}
            <div style={{ display: "flex", gap: "0.5em", flexWrap: "wrap" }}>
                <Chip icon={<LuDatabase />} label={apiName} size="small" />
                <Chip label={`${search.vectorDimensions} dimensions`} size="small" />
            </div>
        </PressableCard>
    )
}
