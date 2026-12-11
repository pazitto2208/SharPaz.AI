import { z } from "zod"

export const AIAgentApiTypeSchema = z.string().trim().min(1)

// Default service keys registered in the backend (SharPaz.AI.Agents AIAgentApiType)
export const AIAgentApiDefaultTypes = [
    "Llamasharp",
    "OpenAI",
    "AzureOpenAI",
    "MicrosoftFoundry",
    "GoogleGemini",
] as const

export const AIAgentApiSchema = z.object({
    id: z.guid(),
    name: z.string().refine(value => value.trim().length > 0),
    apiType: AIAgentApiTypeSchema,
    endpoint: z.string().nullish(),
    key: z.string().nullish(),
    createdAt: z.iso.datetime({ offset: true }),
})

export const AIAgentApiArraySchema = z.array(AIAgentApiSchema)

export type AIAgentApiTypeModel = z.infer<typeof AIAgentApiTypeSchema>
export type AIAgentApiModel = z.infer<typeof AIAgentApiSchema>
