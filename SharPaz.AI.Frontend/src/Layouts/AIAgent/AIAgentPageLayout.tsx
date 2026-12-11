import { useParams, Outlet, Navigate } from "react-router-dom"
import { AIAgentProvider } from "../../Contexts/AIAgent/AIAgentContext.tsx"
import { useAIAgentsContext } from "../../Contexts/AIAgent/AIAgentsContext.tsx"
import { AIAgentInstructionsProvider } from "../../Contexts/AIAgent/AIAgentInstructionsContext.tsx"
import { AIAgentConfigurationProvider } from "../../Contexts/AIAgent/AIAgentConfigurationContext.tsx"
import { AIAgentOpenApiToolsProvider } from "../../Contexts/AIAgent/AIAgentOpenApiToolsContext.tsx"

export default function AIAgentPageLayout() {
    const aiAgentsContext = useAIAgentsContext()
    const params = useParams<{ agentName: string }>()
    const agent = aiAgentsContext.agents.find(a => a.name === params.agentName)

    if (!agent) return <Navigate to={'/ai-agents'} />

    return (
        <AIAgentProvider
            agent={agent}
        >
            <AIAgentOpenApiToolsProvider agentName={agent.name}>
                <AIAgentInstructionsProvider
                    agent={agent}
                > 
                    <AIAgentConfigurationProvider
                        agent={agent}
                    >
                        <Outlet />
                    </AIAgentConfigurationProvider>
                </AIAgentInstructionsProvider>
            </AIAgentOpenApiToolsProvider>
        </AIAgentProvider>
    )
}