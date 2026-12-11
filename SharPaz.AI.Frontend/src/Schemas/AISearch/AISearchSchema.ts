import { z } from "zod"

export const AISearchIndexNameSchema = z.string().trim().min(1).max(50).regex(
    /^[A-Za-z_$]+$/,
    "The name can contain only letters, underscores, and dollar signs.",
)

export const AISearchSchema = z.object({
    id: z.guid(),
    aiSearchApiId: z.guid(),
    name: AISearchIndexNameSchema,
    description: z.string().trim().min(1).max(500).nullish(),
    vectorDimensions: z.number().int().positive(),
    createdAt: z.iso.datetime({ offset: true }),
})

export const AISearchArraySchema = z.array(AISearchSchema)

export type AISearchModel = z.infer<typeof AISearchSchema>

export const AISearchApiTypeSchema = z.string().trim().min(1)

// Default service keys registered in the backend (SharPaz.AI.Search AISearchApiType)
export const AISearchApiDefaultTypes = [
    "LocalLiteDBSearch",
] as const

export const AISearchApiSchema = z.object({
    id: z.guid(),
    name: z.string().trim().min(1).max(100),
    apiType: AISearchApiTypeSchema,
    endpoint: z.string().url().nullish(),
    apiKey: z.string().nullish(),
    createdAt: z.iso.datetime({ offset: true }),
})

export const AISearchApiArraySchema = z.array(AISearchApiSchema)

export type AISearchApiTypeModel = z.infer<typeof AISearchApiTypeSchema>
export type AISearchApiModel = z.infer<typeof AISearchApiSchema>

export const AISearchTypeSchema = z.enum(["Text", "Vector", "Hybrid"])
export type AISearchTypeModel = z.infer<typeof AISearchTypeSchema>

export const AISearchResultSchema = z.object({
    score: z.number(),
    document: z.object({
        id: z.guid(),
        name: z.string(),
        content: z.string(),
        contentVector: z.array(z.number()),
        pageNumber: z.number().nullable().optional(),
    }),
})

export const AISearchResultArraySchema = z.array(AISearchResultSchema)
export type AISearchResultModel = z.infer<typeof AISearchResultSchema>
