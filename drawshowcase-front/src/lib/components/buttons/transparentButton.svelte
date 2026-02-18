<script lang="ts">
	let { buttonText, onClick, isActive } = $props();
</script>

<button
	type="button"
	onclick={(e) => {
		(e.preventDefault(), onClick(), (isActive = true));
	}}
	class="btn w-1/8 {isActive ? 'active' : ''}">{buttonText}</button
>

<style>
	.btn {
		background-color: transparent;
		border: none;
		border-radius: 16px;
		padding: 0.5em 1em;
		cursor: pointer;
		transition:
			background-color 0.5s ease,
			box-shadow 0.5s ease !important;
	}

	.btn:focus {
		outline: none;
	}

	.btn.active {
		background-color: var(--color-accent-3);
		box-shadow: 0 0 15px var(--color-accent-3);
	}
</style>
