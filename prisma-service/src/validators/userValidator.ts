import { z } from 'zod';

export const userLookupByEmailSchema = z.object({
  email: z.string().email().max(150),
});

