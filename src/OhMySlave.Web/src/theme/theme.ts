import { createTheme, alpha, ThemeOptions } from '@mui/material/styles';

// Material Design 3 色彩系统 - 基于现代蓝色调
declare module '@mui/material/styles' {
  interface Theme {
    status: {
      success: string;
      warning: string;
      error: string;
      info: string;
    };
  }
  interface ThemeOptions {
    status?: {
      success?: string;
      warning?: string;
      error?: string;
      info?: string;
    };
  }
  interface Palette {
    tertiary: Palette['primary'];
  }
  interface PaletteOptions {
    tertiary?: PaletteOptions['primary'];
  }
}

// 色彩配置 - Material Design 3 Token 风格
const primaryColor = {
  light: '#63a4ff',
  main: '#1976d2',
  dark: '#0d47a1',
  contrastText: '#ffffff',
};

const secondaryColor = {
  light: '#ff8a65',
  main: '#f44336',
  dark: '#c62828',
  contrastText: '#ffffff',
};

const tertiaryColor = {
  light: '#80cbc4',
  main: '#26a69a',
  dark: '#00695c',
  contrastText: '#ffffff',
};

// 浅色模式背景 - 优化对比度和视觉层次
const lightBackground = {
  default: '#f8fafc',
  paper: '#ffffff',
  paperElevated: '#ffffff',
};

// 深色模式背景
const darkBackground = {
  default: '#0f172a',
  paper: '#1e293b',
  paperElevated: '#334155',
};

// 圆角配置 - MD3 风格
const borderRadius = {
  xs: 4,
  sm: 8,
  md: 12,
  lg: 16,
  xl: 24,
  full: 9999,
};

// 阴影配置 - MD3 风格
const shadows = [
  'none',
  '0 1px 2px 0 rgba(0, 0, 0, 0.05)',
  '0 1px 3px 0 rgba(0, 0, 0, 0.1), 0 1px 2px -1px rgba(0, 0, 0, 0.1)',
  '0 4px 6px -1px rgba(0, 0, 0, 0.1), 0 2px 4px -2px rgba(0, 0, 0, 0.1)',
  '0 6px 8px -1px rgba(0, 0, 0, 0.12), 0 4px 6px -2px rgba(0, 0, 0, 0.08)',
  '0 8px 10px -1px rgba(0, 0, 0, 0.14), 0 4px 6px -2px rgba(0, 0, 0, 0.06)',
  '0 10px 15px -3px rgba(0, 0, 0, 0.1), 0 4px 6px -4px rgba(0, 0, 0, 0.1)',
  '0 12px 20px -4px rgba(0, 0, 0, 0.12), 0 6px 8px -4px rgba(0, 0, 0, 0.08)',
  '0 16px 24px -6px rgba(0, 0, 0, 0.14), 0 8px 12px -6px rgba(0, 0, 0, 0.1)',
  '0 20px 28px -8px rgba(0, 0, 0, 0.16), 0 10px 16px -8px rgba(0, 0, 0, 0.12)',
  '0 24px 32px -10px rgba(0, 0, 0, 0.18), 0 12px 20px -10px rgba(0, 0, 0, 0.14)',
  '0 28px 36px -12px rgba(0, 0, 0, 0.2), 0 14px 24px -12px rgba(0, 0, 0, 0.16)',
  '0 32px 40px -14px rgba(0, 0, 0, 0.22), 0 16px 28px -14px rgba(0, 0, 0, 0.18)',
  '0 36px 44px -16px rgba(0, 0, 0, 0.24), 0 18px 32px -16px rgba(0, 0, 0, 0.2)',
  '0 40px 48px -18px rgba(0, 0, 0, 0.26), 0 20px 36px -18px rgba(0, 0, 0, 0.22)',
  '0 44px 52px -20px rgba(0, 0, 0, 0.28), 0 22px 40px -20px rgba(0, 0, 0, 0.24)',
  '0 48px 56px -22px rgba(0, 0, 0, 0.3), 0 24px 44px -22px rgba(0, 0, 0, 0.26)',
  '0 52px 60px -24px rgba(0, 0, 0, 0.32), 0 26px 48px -24px rgba(0, 0, 0, 0.28)',
  '0 56px 64px -26px rgba(0, 0, 0, 0.34), 0 28px 52px -26px rgba(0, 0, 0, 0.3)',
  '0 60px 68px -28px rgba(0, 0, 0, 0.36), 0 30px 56px -28px rgba(0, 0, 0, 0.32)',
  '0 64px 72px -30px rgba(0, 0, 0, 0.38), 0 32px 60px -30px rgba(0, 0, 0, 0.34)',
  '0 68px 76px -32px rgba(0, 0, 0, 0.4), 0 34px 64px -32px rgba(0, 0, 0, 0.36)',
  '0 72px 80px -34px rgba(0, 0, 0, 0.42), 0 36px 68px -34px rgba(0, 0, 0, 0.38)',
  '0 76px 84px -36px rgba(0, 0, 0, 0.44), 0 38px 72px -36px rgba(0, 0, 0, 0.4)',
  '0 80px 88px -38px rgba(0, 0, 0, 0.46), 0 40px 76px -38px rgba(0, 0, 0, 0.42)',
];

// 动画配置
const transitions = {
  duration: {
    shortest: 150,
    shorter: 200,
    short: 250,
    standard: 300,
    complex: 375,
    enteringScreen: 225,
    leavingScreen: 195,
  },
  easing: {
    easeInOut: 'cubic-bezier(0.4, 0, 0.2, 1)',
    easeOut: 'cubic-bezier(0.0, 0, 0.2, 1)',
    easeIn: 'cubic-bezier(0.4, 0, 1, 1)',
    sharp: 'cubic-bezier(0.4, 0, 0.6, 1)',
  },
};

// 浅色主题配置
export const lightThemeOptions: ThemeOptions = {
  palette: {
    mode: 'light',
    primary: primaryColor,
    secondary: secondaryColor,
    tertiary: tertiaryColor,
    background: lightBackground,
    text: {
      primary: '#0f172a',
      secondary: '#475569',
      disabled: '#94a3b8',
    },
    success: {
      light: '#4ade80',
      main: '#22c55e',
      dark: '#16a34a',
      contrastText: '#ffffff',
    },
    warning: {
      light: '#fbbf24',
      main: '#f59e0b',
      dark: '#d97706',
      contrastText: '#ffffff',
    },
    error: {
      light: '#f87171',
      main: '#ef4444',
      dark: '#dc2626',
      contrastText: '#ffffff',
    },
    info: {
      light: '#38bdf8',
      main: '#0ea5e9',
      dark: '#0284c7',
      contrastText: '#ffffff',
    },
    grey: {
      50: '#f8fafc',
      100: '#f1f5f9',
      200: '#e2e8f0',
      300: '#cbd5e1',
      400: '#94a3b8',
      500: '#64748b',
      600: '#475569',
      700: '#334155',
      800: '#1e293b',
      900: '#0f172a',
    },
    divider: alpha('#cbd5e1', 0.8),
    action: {
      hover: alpha('#1976d2', 0.04),
      selected: alpha('#1976d2', 0.12),
      disabled: alpha('#94a3b8', 0.38),
      disabledBackground: alpha('#94a3b8', 0.12),
    },
  },
  status: {
    success: '#22c55e',
    warning: '#f59e0b',
    error: '#ef4444',
    info: '#0ea5e9',
  },
  typography: {
    fontFamily: '"Inter", "Noto Sans SC", -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif',
    h1: {
      fontWeight: 700,
      letterSpacing: '-0.02em',
    },
    h2: {
      fontWeight: 700,
      letterSpacing: '-0.01em',
    },
    h3: {
      fontWeight: 600,
      letterSpacing: '-0.01em',
    },
    h4: {
      fontWeight: 600,
      letterSpacing: '0',
    },
    h5: {
      fontWeight: 600,
      letterSpacing: '0',
    },
    h6: {
      fontWeight: 600,
      letterSpacing: '0.01em',
    },
    subtitle1: {
      fontWeight: 500,
      letterSpacing: '0.01em',
    },
    subtitle2: {
      fontWeight: 500,
      letterSpacing: '0.02em',
    },
    body1: {
      letterSpacing: '0.01em',
    },
    body2: {
      letterSpacing: '0.02em',
    },
    button: {
      fontWeight: 600,
      letterSpacing: '0.03em',
      textTransform: 'none' as const,
    },
  },
  shape: {
    borderRadius: borderRadius.sm,
  },
  shadows: shadows as any,
  components: {
    MuiButton: {
      styleOverrides: {
        root: {
          borderRadius: borderRadius.md,
          padding: '10px 20px',
          fontWeight: 600,
          transition: 'all 200ms cubic-bezier(0.4, 0, 0.2, 1)',
          '&:hover': {
            transform: 'translateY(-1px)',
            boxShadow: '0 4px 12px rgba(0, 0, 0, 0.15)',
          },
        },
        contained: {
          boxShadow: '0 2px 4px rgba(0, 0, 0, 0.1)',
          '&:hover': {
            boxShadow: '0 6px 16px rgba(0, 0, 0, 0.15)',
          },
        },
        outlined: {
          borderWidth: '1.5px',
          '&:hover': {
            borderWidth: '1.5px',
          },
        },
        sizeSmall: {
          padding: '6px 12px',
          fontSize: '0.8125rem',
        },
        sizeLarge: {
          padding: '14px 28px',
          fontSize: '0.9375rem',
        },
      },
    },
    MuiCard: {
      styleOverrides: {
        root: {
          borderRadius: borderRadius.lg,
          boxShadow: '0 1px 3px 0 rgba(0, 0, 0, 0.1), 0 1px 2px -1px rgba(0, 0, 0, 0.1)',
          transition: 'all 200ms cubic-bezier(0.4, 0, 0.2, 1)',
          '&:hover': {
            boxShadow: '0 10px 15px -3px rgba(0, 0, 0, 0.1), 0 4px 6px -4px rgba(0, 0, 0, 0.1)',
          },
          backgroundColor: lightBackground.paper,
        },
      },
    },
    MuiPaper: {
      styleOverrides: {
        root: {
          borderRadius: borderRadius.lg,
          backgroundImage: 'none',
          backgroundColor: lightBackground.paper,
        },
        elevation1: {
          boxShadow: '0 1px 3px 0 rgba(0, 0, 0, 0.1), 0 1px 2px -1px rgba(0, 0, 0, 0.1)',
        },
        elevation2: {
          boxShadow: '0 4px 6px -1px rgba(0, 0, 0, 0.1), 0 2px 4px -2px rgba(0, 0, 0, 0.1)',
        },
        elevation3: {
          boxShadow: '0 10px 15px -3px rgba(0, 0, 0, 0.1), 0 4px 6px -4px rgba(0, 0, 0, 0.1)',
        },
      },
    },
    MuiTextField: {
      styleOverrides: {
        root: {
          '& .MuiOutlinedInput-root': {
            borderRadius: borderRadius.md,
            transition: 'all 150ms cubic-bezier(0.4, 0, 0.2, 1)',
            '&:hover .MuiOutlinedInput-notchedOutline': {
              borderColor: primaryColor.main,
            },
            '&.Mui-focused .MuiOutlinedInput-notchedOutline': {
              borderWidth: 2,
              borderColor: primaryColor.main,
            },
          },
        },
      },
    },
    MuiOutlinedInput: {
      styleOverrides: {
        root: {
          borderRadius: borderRadius.md,
        },
        notchedOutline: {
          transition: 'all 150ms cubic-bezier(0.4, 0, 0.2, 1)',
        },
      },
    },
    MuiChip: {
      styleOverrides: {
        root: {
          borderRadius: borderRadius.full,
          fontWeight: 500,
        },
      },
    },
    MuiAvatar: {
      styleOverrides: {
        root: {
          borderRadius: borderRadius.md,
        },
      },
    },
    MuiIconButton: {
      styleOverrides: {
        root: {
          borderRadius: borderRadius.md,
          transition: 'all 150ms cubic-bezier(0.4, 0, 0.2, 1)',
          '&:hover': {
            backgroundColor: alpha(primaryColor.main, 0.08),
          },
        },
      },
    },
    MuiDrawer: {
      styleOverrides: {
        paper: {
          borderRight: 'none',
          boxShadow: shadows[4],
        },
      },
    },
    MuiAppBar: {
      styleOverrides: {
        root: {
          boxShadow: shadows[2],
          backgroundImage: 'none',
        },
      },
    },
    MuiListItemButton: {
      styleOverrides: {
        root: {
          borderRadius: borderRadius.md,
          margin: '4px 8px',
          transition: 'all 150ms cubic-bezier(0.4, 0, 0.2, 1)',
          '&.Mui-selected': {
            backgroundColor: alpha(primaryColor.main, 0.12),
            '&:hover': {
              backgroundColor: alpha(primaryColor.main, 0.16),
            },
          },
          '&:hover': {
            backgroundColor: alpha(primaryColor.main, 0.04),
          },
        },
      },
    },
    MuiListItemIcon: {
      styleOverrides: {
        root: {
          minWidth: 40,
          color: 'text.secondary',
        },
      },
    },
    MuiAlert: {
      styleOverrides: {
        root: {
          borderRadius: borderRadius.md,
          alignItems: 'center',
        },
        standardSuccess: {
          backgroundColor: alpha('#22c55e', 0.1),
          color: '#16a34a',
          '& .MuiAlert-icon': {
            color: '#22c55e',
          },
        },
        standardError: {
          backgroundColor: alpha('#ef4444', 0.1),
          color: '#dc2626',
          '& .MuiAlert-icon': {
            color: '#ef4444',
          },
        },
        standardWarning: {
          backgroundColor: alpha('#f59e0b', 0.1),
          color: '#d97706',
          '& .MuiAlert-icon': {
            color: '#f59e0b',
          },
        },
        standardInfo: {
          backgroundColor: alpha('#0ea5e9', 0.1),
          color: '#0284c7',
          '& .MuiAlert-icon': {
            color: '#0ea5e9',
          },
        },
      },
    },
    MuiSnackbarContent: {
      styleOverrides: {
        root: {
          borderRadius: borderRadius.md,
          boxShadow: shadows[8],
        },
      },
    },
    MuiDialog: {
      styleOverrides: {
        paper: {
          borderRadius: borderRadius.xl,
          boxShadow: shadows[12],
        },
      },
    },
    MuiDialogTitle: {
      styleOverrides: {
        root: {
          padding: 24,
          fontSize: '1.25rem',
          fontWeight: 600,
        },
      },
    },
    MuiDialogContent: {
      styleOverrides: {
        root: {
          padding: '0 24px 24px',
        },
      },
    },
    MuiDialogActions: {
      styleOverrides: {
        root: {
          padding: '16px 24px',
          gap: 8,
        },
      },
    },
    MuiLinearProgress: {
      styleOverrides: {
        root: {
          borderRadius: borderRadius.full,
          height: 8,
        },
      },
    },
    MuiSwitch: {
      styleOverrides: {
        root: {
          '& .MuiSwitch-switchBase.Mui-checked': {
            color: primaryColor.main,
          },
          '& .MuiSwitch-switchBase.Mui-checked + .MuiSwitch-track': {
            backgroundColor: primaryColor.main,
          },
        },
      },
    },
    MuiSlider: {
      styleOverrides: {
        root: {
          height: 6,
          borderRadius: borderRadius.full,
        },
        thumb: {
          height: 20,
          width: 20,
          borderRadius: borderRadius.full,
          border: `2px solid ${primaryColor.main}`,
          '&:hover': {
            boxShadow: '0 0 0 8px rgba(25, 118, 210, 0.16)',
          },
        },
      },
    },
    // MuiDataGrid 配置已移除 - 需要单独安装 @mui/x-data-grid 类型
    MuiTooltip: {
      styleOverrides: {
        tooltip: {
          borderRadius: borderRadius.md,
          fontSize: '0.75rem',
          padding: '6px 12px',
          backgroundColor: '#1e293b',
        },
      },
    },
    // @ts-ignore - MuiDataGrid from @mui/x-data-grid
    MuiDataGrid: {
      styleOverrides: {
        root: {
          border: 'none',
          borderRadius: borderRadius.lg,
          '& .MuiDataGrid-columnHeaders': {
            borderRadius: `${borderRadius.md} ${borderRadius.md} 0 0`,
            backgroundColor: alpha('#f1f5f9', 0.8),
            borderBottom: `1px solid ${alpha('#cbd5e1', 0.8)}`,
            '& [role="row"] > *': {
              backgroundColor: 'transparent !important',
            },
          },
          '& .MuiDataGrid-cell': {
            borderBottom: `1px solid ${alpha('#e2e8f0', 0.8)}`,
            padding: '12px 16px',
          },
          '& .MuiDataGrid-row:hover': {
            backgroundColor: alpha('#1976d2', 0.04),
          },
          '& .MuiDataGrid-row.Mui-selected': {
            backgroundColor: alpha('#1976d2', 0.08),
            '&:hover': {
              backgroundColor: alpha('#1976d2', 0.12),
            },
          },
          '& .MuiDataGrid-footerContainer': {
            borderTop: `1px solid ${alpha('#e2e8f0', 0.8)}`,
            backgroundColor: alpha('#f8fafc', 0.5),
          },
        },
      },
    },
    MuiBadge: {
      styleOverrides: {
        badge: {
          borderRadius: borderRadius.full,
          minWidth: 18,
          height: 18,
        },
      },
    },
    MuiTab: {
      styleOverrides: {
        root: {
          textTransform: 'none',
          fontWeight: 500,
          borderRadius: borderRadius.md,
          minWidth: 'auto',
          padding: '10px 16px',
        },
      },
    },
    MuiToggleButton: {
      styleOverrides: {
        root: {
          borderRadius: borderRadius.md,
          textTransform: 'none',
        },
      },
    },
  },
};

// 深色主题配置
export const darkThemeOptions: ThemeOptions = {
  palette: {
    mode: 'dark',
    primary: {
      light: '#63a4ff',
      main: '#4dabf7',
      dark: '#2196f3',
      contrastText: '#0f172a',
    },
    secondary: {
      light: '#ff8a65',
      main: '#ff7043',
      dark: '#f44336',
      contrastText: '#0f172a',
    },
    tertiary: {
      light: '#80cbc4',
      main: '#4db6ac',
      dark: '#26a69a',
      contrastText: '#0f172a',
    },
    background: darkBackground,
    text: {
      primary: '#f1f5f9',
      secondary: '#94a3b8',
      disabled: '#64748b',
    },
    success: {
      light: '#4ade80',
      main: '#22c55e',
      dark: '#16a34a',
      contrastText: '#ffffff',
    },
    warning: {
      light: '#fbbf24',
      main: '#f59e0b',
      dark: '#d97706',
      contrastText: '#ffffff',
    },
    error: {
      light: '#f87171',
      main: '#ef4444',
      dark: '#dc2626',
      contrastText: '#ffffff',
    },
    info: {
      light: '#38bdf8',
      main: '#0ea5e9',
      dark: '#0284c7',
      contrastText: '#ffffff',
    },
    grey: {
      50: '#0f172a',
      100: '#1e293b',
      200: '#334155',
      300: '#475569',
      400: '#64748b',
      500: '#94a3b8',
      600: '#cbd5e1',
      700: '#e2e8f0',
      800: '#f1f5f9',
      900: '#f8fafc',
    },
    divider: alpha('#334155', 0.6),
    action: {
      selected: alpha('#4dabf7', 0.16),
    },
  },
  status: {
    success: '#22c55e',
    warning: '#f59e0b',
    error: '#ef4444',
    info: '#0ea5e9',
  },
  components: {
    MuiButton: {
      styleOverrides: {
        root: {
          '&:hover': {
            boxShadow: '0 4px 12px rgba(0, 0, 0, 0.3)',
          },
        },
        contained: {
          boxShadow: '0 2px 4px rgba(0, 0, 0, 0.2)',
          '&:hover': {
            boxShadow: '0 6px 16px rgba(0, 0, 0, 0.3)',
          },
        },
      },
    },
    MuiCard: {
      styleOverrides: {
        root: {
          boxShadow: '0 4px 6px -1px rgba(0, 0, 0, 0.2), 0 2px 4px -2px rgba(0, 0, 0, 0.15)',
          backgroundColor: darkBackground.paper,
        },
      },
    },
    MuiPaper: {
      styleOverrides: {
        root: {
          backgroundColor: darkBackground.paper,
        },
        elevation1: {
          boxShadow: '0 2px 4px rgba(0, 0, 0, 0.2)',
        },
        elevation2: {
          boxShadow: '0 4px 8px rgba(0, 0, 0, 0.25)',
        },
        elevation3: {
          boxShadow: '0 6px 12px rgba(0, 0, 0, 0.3)',
        },
      },
    },
    MuiDrawer: {
      styleOverrides: {
        paper: {
          backgroundColor: darkBackground.paper,
        },
      },
    },
    MuiListItemButton: {
      styleOverrides: {
        root: {
          '&.Mui-selected': {
            backgroundColor: alpha('#4dabf7', 0.16),
            '&:hover': {
              backgroundColor: alpha('#4dabf7', 0.2),
            },
          },
          '&:hover': {
            backgroundColor: alpha('#4dabf7', 0.08),
          },
        },
      },
    },
    MuiIconButton: {
      styleOverrides: {
        root: {
          '&:hover': {
            backgroundColor: alpha('#4dabf7', 0.12),
          },
        },
      },
    },
    // MuiDataGrid 配置已移除 - 需要单独安装 @mui/x-data-grid 类型
    MuiTextField: {
      styleOverrides: {
        root: {
          '& .MuiOutlinedInput-root': {
            backgroundColor: alpha('#1e293b', 0.5),
            '&:hover .MuiOutlinedInput-notchedOutline': {
              borderColor: '#4dabf7',
            },
            '&.Mui-focused .MuiOutlinedInput-notchedOutline': {
              borderColor: '#4dabf7',
            },
          },
        },
      },
    },
    MuiAlert: {
      styleOverrides: {
        standardSuccess: {
          backgroundColor: alpha('#22c55e', 0.15),
          color: '#4ade80',
        },
        standardError: {
          backgroundColor: alpha('#ef4444', 0.15),
          color: '#f87171',
        },
        standardWarning: {
          backgroundColor: alpha('#f59e0b', 0.15),
          color: '#fbbf24',
        },
        standardInfo: {
          backgroundColor: alpha('#0ea5e9', 0.15),
          color: '#38bdf8',
        },
      },
    },
    // @ts-ignore - MuiDataGrid from @mui/x-data-grid
    MuiDataGrid: {
      styleOverrides: {
        root: {
          border: 'none',
          borderRadius: borderRadius.lg,
          '& .MuiDataGrid-columnHeaders': {
            borderRadius: `${borderRadius.md} ${borderRadius.md} 0 0`,
            backgroundColor: alpha('#1e293b', 0.6),
            borderBottom: `1px solid ${alpha('#334155', 0.6)}`,
            '& [role="row"] > *': {
              backgroundColor: 'transparent !important',
            },
          },
          '& .MuiDataGrid-cell': {
            borderBottom: `1px solid ${alpha('#334155', 0.6)}`,
            padding: '12px 16px',
          },
          '& .MuiDataGrid-row:hover': {
            backgroundColor: alpha('#4dabf7', 0.08),
          },
          '& .MuiDataGrid-row.Mui-selected': {
            backgroundColor: alpha('#4dabf7', 0.16),
            '&:hover': {
              backgroundColor: alpha('#4dabf7', 0.2),
            },
          },
          '& .MuiDataGrid-footerContainer': {
            borderTop: `1px solid ${alpha('#334155', 0.6)}`,
            backgroundColor: alpha('#0f172a', 0.5),
          },
        },
      },
    },
  },
};

// 创建主题函数
export const createAppTheme = (darkMode: boolean = false) => {
  const options = darkMode ? darkThemeOptions : lightThemeOptions;
  return createTheme(options);
};

// 默认导出浅色主题
const theme = createTheme(lightThemeOptions);

export default theme;
