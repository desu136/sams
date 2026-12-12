import { Prisma } from '@prisma/client';
import { NextFunction, Request, Response } from 'express';
import { ZodError } from 'zod';
import { AppError } from '../utils/errors';

export function errorHandler(
  err: unknown,
  _req: Request,
  res: Response,
  _next: NextFunction,
): void {
  if (err instanceof AppError) {
    res.status(err.statusCode).json({
      success: false,
      message: err.message,
      errors: err.errors ?? [],
    });
    return;
  }

  if (err instanceof ZodError) {
    const errors = err.errors.map((issue) => {
      const path = issue.path.length > 0 ? `${issue.path.join('.')}: ` : '';
      return `${path}${issue.message}`;
    });

    res.status(400).json({
      success: false,
      message: 'Internal request validation failed.',
      errors,
    });
    return;
  }

  if (err instanceof Prisma.PrismaClientKnownRequestError) {
    switch (err.code) {
      case 'P2002':
        res.status(409).json({
          success: false,
          message: 'A record with the same unique key already exists.',
          errors: ['Unique constraint violation.'],
        });
        return;
      case 'P2003':
        res.status(409).json({
          success: false,
          message: 'Operation violates a relational integrity constraint.',
          errors: ['Foreign key constraint violation.'],
        });
        return;
      case 'P2025':
        res.status(404).json({
          success: false,
          message: 'Requested record was not found.',
          errors: ['Record not found.'],
        });
        return;
      default:
        res.status(400).json({
          success: false,
          message: 'Database request failed.',
          errors: [`Prisma error code: ${err.code}`],
        });
        return;
    }
  }

  if (err instanceof Prisma.PrismaClientInitializationError) {
    res.status(503).json({
      success: false,
      message: 'Database connection is currently unavailable.',
      errors: ['Database initialization failed.'],
    });
    return;
  }

  console.error('Unhandled error in prisma-service:', err);
  res.status(500).json({
    success: false,
    message: 'An unexpected internal data-service error occurred.',
    errors: [],
  });
}

