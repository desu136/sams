import dotenv from 'dotenv';
import { z } from 'zod';

dotenv.config();

const envSchema = z.object({
  NODE_ENV: z.enum(['development', 'test', 'production']).default('development'),
  HOST: z.string().min(1).default('127.0.0.1'),
  PORT: z.coerce.number().int().min(1).max(65535).default(4001),
  DATABASE_URL: z.string().min(1, 'DATABASE_URL is required'),
  SERVICE_AUTH_SECRET: z
    .string()
    .min(16, 'SERVICE_AUTH_SECRET must be at least 16 characters'),
});

const parsed = envSchema.safeParse(process.env);

if (!parsed.success) {
  console.error('Invalid Prisma service environment configuration:', parsed.error.flatten().fieldErrors);
  throw new Error('Environment validation failed for prisma-service.');
}

export const env = parsed.data;

