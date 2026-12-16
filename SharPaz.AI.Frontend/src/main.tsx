import { createBrowserRouter, Navigate, RouterProvider, type RouteObject } from 'react-router-dom'
import { createRoot } from 'react-dom/client'
import App from './App.tsx'
import './index.css'
import { LocalizationProvider } from './Contexts/Localization/LocalizationContext.tsx'
import AIAgentsPage from './Pages/AIAgents/page.tsx'
import AIAgentPage from './Pages/AIAgent/page.tsx'
import AIAgentApisPage from './Pages/AIAgentApis/page.tsx'
import AIAgentPageLayout from './Layouts/AIAgent/AIAgentPageLayout.tsx'
import AIAgentsDashboardPageLayout from './Layouts/AIAgent/AIAgentsDashboardPageLayout.tsx'
import AISearchesPage from './Pages/AISearches/page.tsx'
import AISearchApisPage from './Pages/AISearchApis/page.tsx'
import AISearchPage from './Pages/AISearch/page.tsx'
import AISearchDocumentPage from './Pages/AISearchDocument/page.tsx'
import AISearchesPageLayout from './Layouts/AISearch/AISearchesPageLayout.tsx'
import ChatPage from './Pages/Chat/page.tsx'
import { ConversationsProvider } from './Contexts/Conversation/ConversationsContext.tsx'
import AIAgentsPagesLayout from './Layouts/AIAgent/AIAgentsPagesLayout.tsx'
import AIDocumentsPage from './Pages/AIDocuments/page.tsx'

const routes: RouteObject[] = [
    {
        path: '/',
        element: <LocalizationProvider children={<App />} />,
        children: [
            {
                index: true,
                path: '',
                element: <Navigate to="/ai-agents" replace />,
            },
            {
                path: 'ai-agents',
                element: <AIAgentsPagesLayout />,
                children: [
                    {
                        path: 'chat',
                        element: <ConversationsProvider children={<ChatPage />} />,
                    },
                    {
                        path: '',
                        element: <AIAgentsDashboardPageLayout />,
                        children: [
                            {
                                path: '',
                                index: true,
                                element: <AIAgentsPage />,
                            },
                            {
                                path: 'apis',
                                element: <AIAgentApisPage />,
                            },
                            {
                                path: ':agentName',
                                element: <AIAgentPageLayout />,
                                children: [
                                    {
                                        path: '',
                                        index: true,
                                        element: <AIAgentPage />,
                                    },
                                ],
                            },
                        ]
                    },
                ],
            },
            {
                path: 'ai-searches',
                element: <AISearchesPageLayout />,
                children: [
                    {
                        index: true,
                        element: <AISearchesPage />,
                    },
                    {
                        path: 'apis',
                        element: <AISearchApisPage />,
                    },
                    {
                        path: ':searchId',
                        element: <AISearchPage />,
                    },
                    {
                        path: ':searchId/documents/:documentId',
                        element: <AISearchDocumentPage />,
                    },
                ],
            },
            {
                path: 'ai-documents',
                element: <AIDocumentsPage />,
            },
            {
                path: '*',
                element: <Navigate to="/ai-agents" replace />
            }
        ]
    }
]

const browserRouter = createBrowserRouter(routes)

createRoot(document.getElementById('root')!)
    .render(<RouterProvider router={browserRouter} />)