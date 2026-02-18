<script lang="ts">
	let { buttonText, onClick } = $props();
</script>

<a
	href="/"
	onclick={(e) => {
		(e.preventDefault(), onClick());
	}}
	class="btn-f w-10/12 rounded-lg bg-gradient-to-r from-accent-4 via-accent-1 to-accent-4 py-3 text-center no-underline shadow-lg shadow-accent-1/50"
	>{buttonText}</a
>

<style>
	.btn-f {
		border: none;
		text-decoration: none;
		color: white
	}
</style>
