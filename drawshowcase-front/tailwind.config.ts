/** @type {import('tailwindcss').Config} */
export default {
	content: ['./src/**/*.{html,js,svelte,ts}'],

	theme: {
		extend: {
			animation: {
				meteor: 'meteor 5s linear infinite'
			},
			keyframes: {
				meteor: {
					'0%': { transform: 'rotate(215deg) translateX(0)', opacity: 1 },
					'70%': { opacity: 1 },
					'100%': {
						transform: 'rotate(215deg) translateX(-500px)',
						opacity: 0
					}
				}
			},
			colors: {
				indigo1: 'var(--indigo-1)',
				indigo2: 'var(--indigo-2)',
				accent: 'var(--accent)',
				surface: 'var(--surface)',
				background: 'var(--background)',
				sageGreen: 'var(--sageGreen)',
				deepNavy: 'var(--deepNavy)',
				textGray: 'var(--textGray)',
				indigoBase: 'var(--indigoBase)',
				background2: 'var(--background2)',
				textLight: 'var(--textLight)',
				purpleBlend: 'var(--purpleBlend)'
			},
		}
	},
	plugins: {
		forms: {},
		typography: {}
	}
};
