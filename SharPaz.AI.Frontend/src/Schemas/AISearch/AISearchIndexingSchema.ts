import { z } from "zod"

export const AISearchIndexingStatusSchema = z.enum([
    "Pending",
    "Reading",
    "Read",
    "Chunking",
    "Chunked",
    "Indexing",
    "Completed",
    "Error",
])

export const AISearchIndexingSchema = z.object({
    id: z.guid(),
    aiSearchId: z.guid(),
    documentId: z.guid(),
    documentName: z.string(),
    status: AISearchIndexingStatusSchema,
    pageCount: z.number().int().nullable(),
    chunkCount: z.number().int().nullable(),
    errorMessage: z.string().nullable(),
    createdAt: z.iso.datetime({ offset: true }),
})

export const AISearchIndexingArraySchema = z.array(AISearchIndexingSchema)
export type AISearchIndexingModel = z.infer<typeof AISearchIndexingSchema>
