import { NextFunction, Request, Response } from 'express';
import { listRoles } from '../services/roleService';

export async function getRoles(
  _req: Request,
  res: Response,
  next: NextFunction,
): Promise<void> {
  try {
    const roles = await listRoles();
    res.status(200).json({
      success: true,
      message: 'Roles retrieved successfully.',
      data: roles,
    });
  } catch (error) {
    next(error);
  }
}

