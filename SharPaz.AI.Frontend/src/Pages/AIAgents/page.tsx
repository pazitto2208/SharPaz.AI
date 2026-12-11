import { Button, Typography } from "@mui/material"
import { useLocalizationContext } from "../../Contexts/Localization/LocalizationContext.tsx"
import { useNavigate } from "react-router-dom"
import { useAIAgentsContext } from "../../Contexts/AIAgent/AIAgentsContext.tsx"
import AIAgentCard from "../../Components/Cards/AIAgentCard.tsx"
import { LuCode } from "react-icons/lu"

export default function AIAgentsPage() {
    const localizationContext = useLocalizationContext()
    const aiAgentsContext = useAIAgentsContext()
    const navigate = useNavigate()

    return (
        <>
            <div
                style={{
                    display: 'flex',
                    flexDirection: 'column',
                    gap: '2em',
                    padding: '1em',
                    overflow: 'auto'
                }}
            >
                <div
                    style={{
                        display: 'flex',
                        flexDirection: 'column',
                        gap: '1em',
                    }}
                >
                    <Typography
                        variant="h3"
                    >
                        {localizationContext.t["aiAgentsPageTitle"]}
                    </Typography>
                    <Typography
                        variant="body1"
                    >
                        {localizationContext.t["aiAgentsPageSubtitle"]}
                    </Typography>
                </div>

                <div style={{ display: 'flex', flexDirection: 'column', gap: '1em' }}>
                    <div style={{ display: 'flex', alignItems: 'center', gap: '0.5em', flexWrap: 'wrap' }}>
                        <Typography variant="h5">
                            {localizationContext.t["agents"]} ({aiAgentsContext.agents.length})
                        </Typography>
                        <Button
                            startIcon={<LuCode />}
                            variant="contained"
                            onClick={() => navigate("/ai-agents/apis")}
                        >
                            {localizationContext.t["aiAgentApisPageTitle"]}
                        </Button>
                    </div>

                    <div
                        style={{
                            display: 'grid',
                            gridTemplateColumns: 'repeat(auto-fill, minmax(300px, 1fr))',
                            gap: '1em',
                        }}
                    >
                        {aiAgentsContext.agents.map((a, i) => (
                            <AIAgentCard
                                key={i}
                                agent={a}
                                cardProps={{
                                    variant: 'outlined'
                                }}
                                onClick={() => navigate(`${a.name}`)}
                            />
                        ))}
                    </div>
                </div>
            </div>
        </>
    )
}