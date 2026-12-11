import { Outlet } from "react-router-dom"
import { useAIAgentsContext } from "../../Contexts/AIAgent/AIAgentsContext"
import { useAIAgentApisContext } from "../../Contexts/AIAgent/AIAgentApisContext"
import LoadingPage from "../../Pages/Loading/page"
import Navbar from "../../Components/Navbar/Navbar"

export default function AIAgentsDashboardPageLayout() {
    return (
        <>
            <AIAgentsDashboardOutlet />
        </>
    )
}

function AIAgentsDashboardOutlet() {
    const aiAgentsContext = useAIAgentsContext()
    const aiAgentApisContext = useAIAgentApisContext()
    const loading = aiAgentsContext.loading || aiAgentApisContext.loading

    if (loading) return <LoadingPage />

    return (
        <>
            <Navbar />
            <Outlet />
        </>
    )
}