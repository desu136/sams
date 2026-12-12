import { NextFunction, Request, Response } from 'express';
import { checkDatabaseHealth } from '../services/healthService';

export function livenessCheck(_req: Request, res: Response): void {
  res.status(200).json({
    success: true,
    message: 'Prisma internal service is running.',
    data: {
      service: 'sams-prisma-service',
      timestamp: new Date().toISOString(),
    },
  });
}

export async function internalHealthCheck(
  _req: Request,
  res: Response,
  next: NextFunction,
): Promise<void> {
  try {
    const status = await checkDatabaseHealth();
    res.status(200).json({
      success: true,
      message: 'Prisma service and MySQL connection are healthy.',
      data: status,
    });
  } catch (error) {
    next(error);
  }
}

