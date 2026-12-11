import { z } from "zod"

export const AIAgentConfigurationSchema = z.object({
    id: z.guid(),
    agentName: z.string().trim().min(1),
    isActive: z.boolean(),
    modelId: z.string().refine(value => value.trim().length > 0),
    aiAgentApiId: z.guid(),
    contextSize: z.uint32().nullish(),
    temperature: z.float32().nullish(),
    topP: z.float32().nullish(),
    maxOutputTokens: z.int32().nullish(),
    presencePenalty: z.float32().nullish(),
    topK: z.int32().nullish(),
    createdAt: z.iso.datetime({ offset: true }),
})

export const AIAgentConfigurationArraySchema = z.array(AIAgentConfigurationSchema)

export type AIAgentConfigurationModel = z.infer<typeof AIAgentConfigurationSchema>
