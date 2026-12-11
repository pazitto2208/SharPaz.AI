import { Outlet } from "react-router-dom"
import { AIAgentsProvider, useAIAgentsContext } from "../../Contexts/AIAgent/AIAgentsContext"
import LoadingPage from "../../Pages/Loading/page"
import { AIAgentApisProvider } from "../../Contexts/AIAgent/AIAgentApisContext"

export default function AIAgentsPagesLayout() {
    return (
        <AIAgentsProvider>
            <AIAgentApisProvider>
                <AIAgentsPagesOutlet />
            </AIAgentApisProvider>
        </AIAgentsProvider>
    )
}

function AIAgentsPagesOutlet() {
    const aiAgentsContext = useAIAgentsContext()

    if (aiAgentsContext.loading) return <LoadingPage />

    return (
        <>
            <Outlet />
        </>
    )
}