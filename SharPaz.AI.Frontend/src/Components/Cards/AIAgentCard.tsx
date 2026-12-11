import { AgentCard } from '@a2a-js/sdk'
import { Chip, Typography } from '@mui/material'
import Card from '@mui/material/Card'
import { useLocalizationContext } from '../../Contexts/Localization/LocalizationContext'
import { LuNfc, LuWrench } from 'react-icons/lu'
import PressableCard from './PressableCard'

interface IProps {
    agent: AgentCard
    cardProps?: React.ComponentProps<typeof Card>
    onClick: () => void
}

export default function AIAgentCard(props: IProps) {
    const localizationContext = useLocalizationContext()

    return (
        <PressableCard
            cardProps={props.cardProps}
            onClick={props.onClick}
            style={{ display: 'flex', flexDirection: 'column', height: '100%', width: '100%', gap: '0.5em', alignItems: 'flex-start' }}
        >
            <Typography variant="h6">
                {props.agent.name}
            </Typography>
            <Typography variant="body2" color="textSecondary">
                {props.agent.description}
            </Typography>
            <div
                style={{
                    display: 'flex',
                    flexDirection: 'row',
                    gap: '0.5em',
                    flexWrap: 'wrap',
                }}
            >
                {!!props.agent.skills.length && (
                    <Chip
                        icon={<LuWrench />}
                        label={`${localizationContext.t['tools']}: ${props.agent.skills.length}`}
                    />
                )}

                {props.agent.capabilities?.streaming && (
                    <Chip
                        icon={<LuNfc />}
                        label={localizationContext.t['streaming']}
                    />
                )}
            </div>
        </PressableCard>
    )
}