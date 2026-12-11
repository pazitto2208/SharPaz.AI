import { z } from "zod"

export const AIDocumentApiTypeSchema = z.string().trim().min(1).max(100)

// Default service keys registered in the backend (SharPaz.AI.Document AIDocumentApiType)
export const AIDocumentApiDefaultTypes = [
    "LocalPaddleOCR",
] as const

export const AIDocumentApiSchema = z.object({
    id: z.guid(),
    name: z.string().trim().min(1).max(100),
    apiType: AIDocumentApiTypeSchema,
    isActive: z.boolean(),
    endpoint: z.string().url().nullish(),
    apiKey: z.string().max(4096).nullish(),
    createdAt: z.iso.datetime({ offset: true }),
})

export const AIDocumentApiArraySchema = z.array(AIDocumentApiSchema)

export type AIDocumentApiModel = z.infer<typeof AIDocumentApiSchema>
