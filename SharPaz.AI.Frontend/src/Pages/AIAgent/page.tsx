import { useAIAgentInstructionsContext } from "../../Contexts/AIAgent/AIAgentInstructionsContext"
import { useAIAgentConfigurationContext } from "../../Contexts/AIAgent/AIAgentConfigurationContext"
import { useAIAgentApisContext } from "../../Contexts/AIAgent/AIAgentApisContext"
import { useLocalizationContext } from "../../Contexts/Localization/LocalizationContext"
import Typography from "@mui/material/Typography"
import Accordion from "@mui/material/Accordion"
import AccordionDetails from "@mui/material/AccordionDetails"
import AccordionSummary from "@mui/material/AccordionSummary"
import { LuChevronDown, LuNfc, LuPencil, LuPlus, LuStar, LuTrash, LuWrench } from "react-icons/lu"
import Chip from "@mui/material/Chip"
import Button from "@mui/material/Button"
import { useState, type MouseEvent } from "react"
import { Card, CardContent } from "@mui/material"
import ReactMarkdown from "react-markdown"
import type { AIAgentInstructionsModel } from "../../Schemas/AIAgent/AIAgentInstructionsSchema"
import type { AIAgentConfigurationModel } from "../../Schemas/AIAgent/AIAgentConfigurationSchema"
import type { AIAgentOpenApiToolModel } from "../../Schemas/AIAgent/AIAgentOpenApiToolSchema"
import { useAIAgentOpenApiToolsContext } from "../../Contexts/AIAgent/AIAgentOpenApiToolsContext"
import AIAgentInstructionsDialog from "../../Components/Dialogs/AIAgent/AIAgentInstructionsDialog"
import AIAgentConfigurationDialog from "../../Components/Dialogs/AIAgent/AIAgentConfigurationDialog"
import AIAgentOpenApiToolDialog from "../../Components/Dialogs/AIAgent/AIAgentOpenApiToolDialog"
import ConfirmationDialog from "../../Components/Dialogs/Confirmation/ConfirmationDialog"

export default function AIAgentPage() {
    const localizationContext = useLocalizationContext()
    const aiAgentInstructionsContext = useAIAgentInstructionsContext()
    const aiAgentConfigurationContext = useAIAgentConfigurationContext()
    const aiAgentApisContext = useAIAgentApisContext()
    const aiAgentOpenApiToolsContext = useAIAgentOpenApiToolsContext()
    const [dialogOpen, setDialogOpen] = useState(false)
    const [selectedInstruction, setSelectedInstruction] = useState<AIAgentInstructionsModel | undefined>(undefined)
    const [instructionToDelete, setInstructionToDelete] = useState<AIAgentInstructionsModel | undefined>(undefined)
    const [instructionToSave, setInstructionToSave] = useState<{ instruction: AIAgentInstructionsModel, type: "update" | "create" } | undefined>(undefined)
    const [configurationDialogOpen, setConfigurationDialogOpen] = useState(false)
    const [configurationToDelete, setConfigurationToDelete] = useState<AIAgentConfigurationModel | undefined>(undefined)
    const [configurationToEdit, setConfigurationToEdit] = useState<AIAgentConfigurationModel | undefined>(undefined)
    const [configurationToSave, setConfigurationToSave] = useState<{ configuration: AIAgentConfigurationModel, type: "update" | "create" } | undefined>(undefined)
    const [openApiToolDialogOpen, setOpenApiToolDialogOpen] = useState(false)
    const [openApiToolToEdit, setOpenApiToolToEdit] = useState<AIAgentOpenApiToolModel | undefined>(undefined)
    const [openApiToolToDelete, setOpenApiToolToDelete] = useState<AIAgentOpenApiToolModel | undefined>(undefined)
    const [openApiToolToSave, setOpenApiToolToSave] = useState<{ tool: AIAgentOpenApiToolModel, type: "update" | "create" } | undefined>(undefined)

    const handleInstructionAdd = () => {
        setDialogOpen(true)
        setSelectedInstruction(undefined)
    }

    const handleInstructionEditClick = (event: MouseEvent<HTMLButtonElement>) => {
        const instructionId = event.currentTarget.dataset.instructionId
        const instruction = aiAgentInstructionsContext.instructions.find(item => item.id === instructionId)
        if (!instruction) return
        setSelectedInstruction(instruction)
        setDialogOpen(true)
    }

    const handleInstructionDeleteClick = (event: MouseEvent<HTMLButtonElement>) => {
        const instructionId = event.currentTarget.dataset.instructionId
        const instruction = aiAgentInstructionsContext.instructions.find(item => item.id === instructionId)
        if (!instruction) return
        setInstructionToDelete(instruction)
    }

    const handleInstructionDialogClose = () => {
        setDialogOpen(false)
        setSelectedInstruction(undefined)
    }

    const handleInstructionDialogConfirm = (instruction: AIAgentInstructionsModel, type: "update" | "create") => {
        setInstructionToSave({ instruction, type })
    }

    const handleInstructionDeleteClose = () => {
        setInstructionToDelete(undefined)
    }

    const handleInstructionDeleteConfirm = () => {
        if (!instructionToDelete) return
        aiAgentInstructionsContext.remove(instructionToDelete.id)
        setInstructionToDelete(undefined)
    }

    const handleInstructionSaveClose = () => {
        setInstructionToSave(undefined)
    }

    const handleInstructionSaveConfirm = () => {
        if (!instructionToSave) return
        handleInstructionsDialogConfirm(instructionToSave.instruction, instructionToSave.type)
    }

    const handleInstructionsDialogConfirm = (data: AIAgentInstructionsModel, type: "update" | "create") => {
        setDialogOpen(false)
        setSelectedInstruction(undefined)
        if (type === "update") {
            aiAgentInstructionsContext.update(data)
        } else {
            aiAgentInstructionsContext.create(data)
        }
        setInstructionToSave(undefined)
    }

    const handleConfigurationAdd = () => {
        setConfigurationToEdit(undefined)
        setConfigurationDialogOpen(true)
    }

    const handleConfigurationEditClick = (event: MouseEvent<HTMLButtonElement>) => {
        const configurationId = event.currentTarget.dataset.configurationId
        const configuration = aiAgentConfigurationContext.configurations.find(item => item.id === configurationId)
        if (!configuration) return
        setConfigurationToEdit(configuration)
        setConfigurationDialogOpen(true)
    }

    const handleConfigurationDeleteClick = (event: MouseEvent<HTMLButtonElement>) => {
        const configurationId = event.currentTarget.dataset.configurationId
        const configuration = aiAgentConfigurationContext.configurations.find(item => item.id === configurationId)
        if (!configuration) return
        setConfigurationToDelete(configuration)
    }

    const handleConfigurationDialogClose = () => {
        setConfigurationDialogOpen(false)
        setConfigurationToEdit(undefined)
    }

    const handleConfigurationDialogRequest = (configuration: AIAgentConfigurationModel, type: "update" | "create") => {
        setConfigurationToSave({ configuration, type })
    }

    const handleConfigurationDeleteClose = () => {
        setConfigurationToDelete(undefined)
    }

    const handleConfigurationDeleteConfirm = () => {
        if (!configurationToDelete) return
        aiAgentConfigurationContext.remove(configurationToDelete.id)
        setConfigurationToDelete(undefined)
    }

    const handleConfigurationSaveClose = () => {
        setConfigurationToSave(undefined)
    }

    const handleConfigurationSave = (configuration: AIAgentConfigurationModel, type: "update" | "create") => {
        setConfigurationDialogOpen(false)
        if (type === "update") {
            aiAgentConfigurationContext.update(configuration)
        } else {
            aiAgentConfigurationContext.create(configuration)
        }
        setConfigurationToSave(undefined)
    }

    const handleConfigurationSaveConfirm = () => {
        if (!configurationToSave) return
        handleConfigurationSave(configurationToSave.configuration, configurationToSave.type)
    }

    const handleOpenApiToolAdd = () => {
        setOpenApiToolToEdit(undefined)
        setOpenApiToolDialogOpen(true)
    }

    const handleOpenApiToolEditClick = (event: MouseEvent<HTMLButtonElement>) => {
        const toolId = event.currentTarget.dataset.toolId
        const tool = aiAgentOpenApiToolsContext.tools.find(item => item.id === toolId)
        if (!tool) return
        setOpenApiToolToEdit(tool)
        setOpenApiToolDialogOpen(true)
    }

    const handleOpenApiToolDeleteClick = (event: MouseEvent<HTMLButtonElement>) => {
        const toolId = event.currentTarget.dataset.toolId
        const tool = aiAgentOpenApiToolsContext.tools.find(item => item.id === toolId)
        if (!tool) return
        setOpenApiToolToDelete(tool)
    }

    const handleOpenApiToolDialogClose = () => {
        setOpenApiToolDialogOpen(false)
        setOpenApiToolToEdit(undefined)
    }

    const handleOpenApiToolDialogConfirm = (tool: AIAgentOpenApiToolModel) => {
        setOpenApiToolDialogOpen(false)
        setOpenApiToolToSave({
            tool,
            type: openApiToolToEdit ? "update" : "create"
        })
    }

    const handleOpenApiToolDeleteClose = () => {
        setOpenApiToolToDelete(undefined)
    }

    const handleOpenApiToolDeleteConfirm = () => {
        if (!openApiToolToDelete?.id) return
        void aiAgentOpenApiToolsContext.remove(openApiToolToDelete.id)
        setOpenApiToolToDelete(undefined)
    }

    const handleOpenApiToolSaveClose = () => {
        setOpenApiToolToSave(undefined)
    }

    const handleOpenApiToolSaveConfirm = () => {
        if (!openApiToolToSave) return
        if (openApiToolToSave.type === "update") {
            void aiAgentOpenApiToolsContext.update(openApiToolToSave.tool)
        } else {
            void aiAgentOpenApiToolsContext.create(openApiToolToSave.tool)
        }
        setOpenApiToolToSave(undefined)
    }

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
                        {aiAgentInstructionsContext.agent.name}
                    </Typography>
                    <Typography
                        variant="body1"
                    >
                        {aiAgentInstructionsContext.agent.description}
                    </Typography>
                    <div
                        style={{
                            display: 'flex',
                            flexDirection: 'row',
                            gap: '0.5em',
                            flexWrap: 'wrap',
                        }}
                    >
                        {!!aiAgentInstructionsContext.agent.skills.length && (
                            <Chip
                                icon={<LuWrench />}
                                label={`${localizationContext.t['tools']}: ${aiAgentInstructionsContext.agent.skills.length}`}
                            />
                        )}

                        {aiAgentInstructionsContext.agent.capabilities?.streaming && (
                            <Chip
                                icon={<LuNfc />}
                                label={localizationContext.t['streaming']}
                            />
                        )}
                    </div>
                </div>

                <div
                    style={{
                        display: 'flex',
                        flexDirection: 'column',
                        gap: '1em',
                    }}
                >
                    <div
                        style={{
                            display: 'flex',
                            alignItems: 'center',
                            gap: '0.5em',
                        }}
                    >
                        <Typography variant="h5">
                            {localizationContext.t['configurations']}
                        </Typography>
                        <Button
                            loading={aiAgentConfigurationContext.loading}
                            disabled={aiAgentConfigurationContext.loading}
                            startIcon={<LuPlus />}
                            variant="contained"
                            onClick={handleConfigurationAdd}
                        >
                            {localizationContext.t['add']}
                        </Button>
                    </div>
                    <div>
                        {aiAgentConfigurationContext.configurations.map(configuration => {
                            const api = aiAgentApisContext.apis.find(api => api.id === configuration.aiAgentApiId)

                            return (
                                <Accordion key={configuration.id}>
                                <AccordionSummary expandIcon={<LuChevronDown />}>
                                    <div style={{ display: 'flex', alignItems: 'center', gap: '0.5em' }}>
                                        <Typography>
                                            {configuration.modelId}
                                        </Typography>
                                        {configuration.isActive && (
                                            <Chip
                                                icon={<LuStar />}
                                                label={localizationContext.t['active']}
                                                color="primary"
                                                size="small"
                                            />
                                        )}
                                    </div>
                                </AccordionSummary>
                                <AccordionDetails>
                                    <div
                                        style={{
                                            display: 'flex',
                                            flexDirection: 'column',
                                            gap: '0.5em',
                                        }}
                                    >
                                        {api?.apiType.trim() && (
                                            <Typography variant="body2" color="text.secondary" component="div">
                                                {localizationContext.t['apiType']}:{" "}
                                                <Chip label={api.apiType} size="small" />
                                            </Typography>
                                        )}
                                        <Typography variant="body2">
                                            {localizationContext.t['modelId']}: {configuration.modelId}
                                        </Typography>
                                        {configuration.contextSize != null && (
                                            <Typography variant="body2">
                                                {localizationContext.t['contextSize']}: {configuration.contextSize}
                                            </Typography>
                                        )}
                                        {configuration.temperature != null && (
                                            <Typography variant="body2">
                                                {localizationContext.t['temperature']}: {configuration.temperature}
                                            </Typography>
                                        )}
                                        {configuration.topP != null && (
                                            <Typography variant="body2">
                                                {localizationContext.t['topP']}: {configuration.topP}
                                            </Typography>
                                        )}
                                        {configuration.maxOutputTokens != null && (
                                            <Typography variant="body2">
                                                {localizationContext.t['maxOutputTokens']}: {configuration.maxOutputTokens}
                                            </Typography>
                                        )}
                                        {configuration.presencePenalty != null && (
                                            <Typography variant="body2">
                                                {localizationContext.t['presencePenalty']}: {configuration.presencePenalty}
                                            </Typography>
                                        )}
                                        {configuration.topK != null && (
                                            <Typography variant="body2">
                                                {localizationContext.t['topK']}: {configuration.topK}
                                            </Typography>
                                        )}
                                        <div
                                            style={{
                                                display: 'flex',
                                                alignItems: 'center',
                                                justifyContent: 'flex-end',
                                                gap: '0.5em',
                                                marginTop: '0.5em',
                                            }}
                                        >
                                            <Button
                                                loading={aiAgentConfigurationContext.loading}
                                                startIcon={<LuTrash />}
                                                data-configuration-id={configuration.id}
                                                onClick={handleConfigurationDeleteClick}
                                                variant="contained"
                                                color="error"
                                            >
                                                {localizationContext.t['delete']}
                                            </Button>
                                            <Button
                                                loading={aiAgentConfigurationContext.loading}
                                                startIcon={<LuPencil />}
                                                data-configuration-id={configuration.id}
                                                onClick={handleConfigurationEditClick}
                                                variant="contained"
                                            >
                                                {localizationContext.t['edit']}
                                            </Button>
                                        </div>
                                    </div>
                                </AccordionDetails>
                                </Accordion>
                            )
                        })}
                    </div>
                </div>

                {!!aiAgentInstructionsContext.agent.skills.length && (
                    <div
                        style={{
                            display: 'flex',
                            flexDirection: 'column',
                            gap: '1em',
                        }}
                    >
                        <Typography variant="h5">
                            {`${localizationContext.t['tools']} (${aiAgentInstructionsContext.agent.skills.length})`}
                        </Typography>
                        <div>
                            {aiAgentInstructionsContext.agent.skills.map((skill, index) => (
                                <Accordion
                                    key={index}
                                >
                                    <AccordionSummary
                                        expandIcon={<LuChevronDown />}
                                    >
                                        <Typography>
                                            {skill.name}
                                        </Typography>
                                    </AccordionSummary>
                                    <AccordionDetails>
                                        <Typography variant="body2" color="text.secondary">
                                            {skill.description}
                                        </Typography>
                                    </AccordionDetails>
                                </  Accordion>
                            ))}
                        </div>
                    </div>
                )}

                <section style={{ display: "flex", flexDirection: "column", gap: "1em" }}>
                    <div style={{ display: "flex", alignItems: "center", gap: "0.5em" }}>
                        <Typography variant="h5">
                            {localizationContext.t["openApiTools"]} ({aiAgentOpenApiToolsContext.tools.length})
                        </Typography>
                        <Button
                            loading={aiAgentOpenApiToolsContext.loading}
                            disabled={aiAgentOpenApiToolsContext.loading}
                            startIcon={<LuPlus />}
                            variant="contained"
                            onClick={handleOpenApiToolAdd}
                        >
                            {localizationContext.t["add"]}
                        </Button>
                    </div>
                    <div>
                        {aiAgentOpenApiToolsContext.tools.map(tool => (
                            <Accordion key={tool.id}>
                                <AccordionSummary expandIcon={<LuChevronDown />}>
                                    <div style={{ display: "flex", alignItems: "center", gap: "0.5em" }}>
                                        <Typography>{tool.title}</Typography>
                                        <Chip
                                            size="small"
                                            label={localizationContext.t[
                                                tool.authenticationType === "None"
                                                    ? "noAuthentication"
                                                    : tool.authenticationType === "ApiKey"
                                                        ? "apiKey"
                                                        : "bearerToken"
                                            ]}
                                        />
                                    </div>
                                </AccordionSummary>
                                <AccordionDetails>
                                    <div style={{ display: "flex", flexDirection: "column", gap: "0.75em" }}>
                                        <Typography variant="body2" color="text.secondary">
                                            {tool.description}
                                        </Typography>
                                        <Typography variant="body2" color="text.secondary">
                                            {localizationContext.t["openApiUrl"]}: {tool.openApiUrl}
                                        </Typography>
                                        {tool.authenticationType !== "None" && (
                                            <Typography variant="body2" color="text.secondary">
                                                {localizationContext.t["authenticationSecretConfigured"]}
                                            </Typography>
                                        )}
                                        <div style={{ display: "flex", justifyContent: "flex-end", gap: "0.5em" }}>
                                            <Button
                                                loading={aiAgentOpenApiToolsContext.loading}
                                                startIcon={<LuTrash />}
                                                data-tool-id={tool.id}
                                                onClick={handleOpenApiToolDeleteClick}
                                                variant="contained"
                                                color="error"
                                            >
                                                {localizationContext.t["delete"]}
                                            </Button>
                                            <Button
                                                loading={aiAgentOpenApiToolsContext.loading}
                                                startIcon={<LuPencil />}
                                                data-tool-id={tool.id}
                                                onClick={handleOpenApiToolEditClick}
                                                variant="contained"
                                            >
                                                {localizationContext.t["edit"]}
                                            </Button>
                                        </div>
                                    </div>
                                </AccordionDetails>
                            </Accordion>
                        ))}
                    </div>
                </section>

                <div
                    style={{
                        display: 'flex',
                        flexDirection: 'column',
                        gap: '1em',
                    }}
                >
                    <div
                        style={{
                            display: 'flex',
                            alignItems: 'center',
                            gap: '0.5em',
                        }}
                    >
                        <Typography variant="h5">
                            {localizationContext.t['instructions']} ({aiAgentInstructionsContext.instructions.length})
                        </Typography>
                        <Button
                            loading={aiAgentInstructionsContext.loading}
                            startIcon={<LuPlus />}
                            variant="contained"
                            onClick={handleInstructionAdd}
                        >
                            {localizationContext.t['add']}
                        </Button>
                    </div>

                    <div>
                        {aiAgentInstructionsContext.instructions.map((instruction, index) => (
                            <Accordion key={index}>
                                <AccordionSummary
                                    expandIcon={<LuChevronDown />}
                                >
                                    <div
                                        style={{
                                            display: 'flex',
                                            alignItems: 'center',
                                            gap: '0.5em',
                                        }}
                                    >
                                        <Typography>
                                            {instruction.name}
                                        </Typography>
                                        {instruction.isActive && (
                                            <Chip
                                                icon={<LuStar />}
                                                label={localizationContext.t['active']}
                                                color="primary"
                                            />
                                        )}
                                    </div>
                                </AccordionSummary>
                                <AccordionDetails>
                                    <div
                                        style={{
                                            display: 'flex',
                                            flexDirection: 'column',
                                            gap: '1em',
                                        }}
                                    >
                                        <Card variant="outlined">
                                            <CardContent>
                                                <Typography
                                                    component={'div'}
                                                    variant="body2"
                                                >
                                                    <ReactMarkdown>
                                                        {instruction.text}
                                                    </ReactMarkdown>
                                                </Typography>
                                            </CardContent>
                                        </Card>

                                        <div
                                            style={{
                                                display: 'flex',
                                                alignItems: 'center',
                                                justifyContent: 'flex-end',
                                                gap: '0.5em',
                                            }}
                                        >
                                            <Button
                                                loading={aiAgentInstructionsContext.loading}
                                                startIcon={<LuTrash />}
                                                data-instruction-id={instruction.id}
                                                onClick={handleInstructionDeleteClick}
                                                variant="contained"
                                                color="error"
                                            >
                                                {localizationContext.t['delete']}
                                            </Button>
                                            <Button
                                                loading={aiAgentInstructionsContext.loading}
                                                startIcon={<LuPencil />}
                                                data-instruction-id={instruction.id}
                                                onClick={handleInstructionEditClick}
                                                variant="contained"
                                            >
                                                {localizationContext.t['edit']}
                                            </Button>
                                        </div>
                                    </div>
                                </AccordionDetails>
                            </Accordion>
                        ))}
                    </div>
                </div>
            </div>


            {(dialogOpen || selectedInstruction) && (
                <AIAgentInstructionsDialog
                    agentName={aiAgentInstructionsContext.agent.name}
                    data={selectedInstruction}
                    onClose={handleInstructionDialogClose}
                    onConfirm={handleInstructionDialogConfirm}
                />
            )}

            {instructionToDelete && (
                <ConfirmationDialog
                    title={localizationContext.t['deleteInstructionDialogTitle']}
                    description={localizationContext.t['deleteInstructionDialogDescription']}
                    onClose={handleInstructionDeleteClose}
                    onConfirm={handleInstructionDeleteConfirm}
                />
            )}

            {instructionToSave && (
                <ConfirmationDialog
                    title={instructionToSave.type === "create" ? localizationContext.t['createInstructionDialogTitle'] : localizationContext.t['updateInstructionDialogTitle']}
                    description={instructionToSave.type === "create" ? localizationContext.t['createInstructionDialogDescription'] : localizationContext.t['updateInstructionDialogDescription']}
                    onClose={handleInstructionSaveClose}
                    onConfirm={handleInstructionSaveConfirm}
                />
            )}

            {configurationDialogOpen && (
                <AIAgentConfigurationDialog
                    agentName={aiAgentInstructionsContext.agent.name}
                    apis={aiAgentApisContext.apis}
                    data={configurationToEdit}
                    onClose={handleConfigurationDialogClose}
                    onConfirm={handleConfigurationDialogRequest}
                />
            )}

            {configurationToDelete && (
                <ConfirmationDialog
                    title={localizationContext.t['deleteConfigurationDialogTitle']}
                    description={localizationContext.t['deleteConfigurationDialogDescription']}
                    onClose={handleConfigurationDeleteClose}
                    onConfirm={handleConfigurationDeleteConfirm}
                />
            )}

            {configurationToSave && (
                <ConfirmationDialog
                    title={localizationContext.t[configurationToSave.type === "create" ? "createConfigurationDialogTitle" : "updateConfigurationDialogTitle"]}
                    description={localizationContext.t[configurationToSave.type === "create" ? "createConfigurationDialogDescription" : "updateConfigurationDialogDescription"]}
                    onClose={handleConfigurationSaveClose}
                    onConfirm={handleConfigurationSaveConfirm}
                />
            )}

            {openApiToolDialogOpen && (
                <AIAgentOpenApiToolDialog
                    agentName={aiAgentInstructionsContext.agent.name}
                    data={openApiToolToEdit}
                    onClose={handleOpenApiToolDialogClose}
                    onConfirm={handleOpenApiToolDialogConfirm}
                />
            )}

            {openApiToolToDelete && (
                <ConfirmationDialog
                    title={localizationContext.t["deleteOpenApiToolDialogTitle"]}
                    description={localizationContext.t["deleteOpenApiToolDialogDescription"]}
                    onClose={handleOpenApiToolDeleteClose}
                    onConfirm={handleOpenApiToolDeleteConfirm}
                />
            )}

            {openApiToolToSave && (
                <ConfirmationDialog
                    title={localizationContext.t[
                        openApiToolToSave.type === "update" ? "updateOpenApiToolDialogTitle" : "createOpenApiToolDialogTitle"
                    ]}
                    description={localizationContext.t[
                        openApiToolToSave.type === "update" ? "updateOpenApiToolDialogDescription" : "createOpenApiToolDialogDescription"
                    ]}
                    onClose={handleOpenApiToolSaveClose}
                    onConfirm={handleOpenApiToolSaveConfirm}
                />
            )}
        </>
    )
}