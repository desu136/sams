import { prisma } from '../config/prisma';

export interface DatabaseHealthStatus {
  service: string;
  database: 'connected' | 'unreachable';
  timestamp: string;
}

export async function checkDatabaseHealth(): Promise<DatabaseHealthStatus> {
  await prisma.$queryRaw`SELECT 1`;
  return {
    service: 'sams-prisma-service',
    database: 'connected',
    timestamp: new Date().toISOString(),
  };
}

