import { z } from "zod"

export const ConversationSchema = z.object({
    id: z.guid(),
    agentName: z.string().refine(value => value.trim().length > 0),
    title: z.string().nullable().nullish(),
    updatedAt: z.iso.datetime({ offset: true }).nullish(),
    blobContainerName: z.string().min(1),
    blobPath: z.string().min(1),
    createdAt: z.iso.datetime({ offset: true }),
})

export const ConversationArraySchema = z.array(ConversationSchema)

export type ConversationModel = z.infer<typeof ConversationSchema>