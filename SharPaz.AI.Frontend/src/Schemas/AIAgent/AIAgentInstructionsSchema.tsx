import { z } from "zod"

export const AIAgentInstructionsSchema = z.object({ 
    id: z.guid(),
    name: z.string().refine(value => value.trim().length > 0),
    agentName: z.string().refine(value => value.trim().length > 0),
    text: z.string().min(1),
    isActive: z.boolean(),
    createdAt: z.iso.datetime({ offset: true }),
})

export const AIAgentInstructionsArraySchema = z.array(AIAgentInstructionsSchema)

export type AIAgentInstructionsModel = z.infer<typeof AIAgentInstructionsSchema>