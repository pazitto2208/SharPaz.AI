import { z } from "zod"

export const AIAgentOpenApiToolSchema = z.object({
    id: z.guid(),
    agentName: z.string().trim().min(1),
    title: z.string().trim().min(1).max(120),
    description: z.string().trim().min(1).max(2000),
    openApiUrl: z.url({ protocol: /^https?$/ }),
    authenticationType: z.enum(["None", "ApiKey", "Bearer"]),
    apiKeyHeaderName: z.string().nullish(),
    authenticationSecret: z.string().nullish(),
    createdAt: z.iso.datetime({ offset: true }).optional(),
})

export const AIAgentOpenApiToolArraySchema = z.array(AIAgentOpenApiToolSchema)

export type AIAgentOpenApiToolModel = z.infer<typeof AIAgentOpenApiToolSchema>
