import { Outlet } from "react-router-dom"
import { AISearchApisProvider, useAISearchApisContext } from "../../Contexts/AISearch/AISearchApisContext"
import { AISearchIndexingsProvider } from "../../Contexts/AISearch/AISearchIndexingsContext"
import { AISearchesProvider, useAISearchesContext } from "../../Contexts/AISearch/AISearchesContext"
import LoadingPage from "../../Pages/Loading/page"
import Navbar from "../../Components/Navbar/Navbar"

export default function AISearchesPageLayout() {
    return (
        <AISearchApisProvider>
            <AISearchIndexingsProvider>
                <AISearchesProvider>
                    <AISearchesOutlet />
                </AISearchesProvider>
            </AISearchIndexingsProvider>
        </AISearchApisProvider>
    )
}

function AISearchesOutlet() {
    const searchesContext = useAISearchesContext()
    const apisContext = useAISearchApisContext()

    if (searchesContext.loading || apisContext.loading) return <LoadingPage />

    return (
        <>
            <Navbar />
            <Outlet />
        </>
    )
}
