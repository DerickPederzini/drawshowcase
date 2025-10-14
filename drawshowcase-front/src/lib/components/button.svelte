<script lang="ts">
	let { buttonText, onClick } = $props();
</script>

<a
	href="#"
	onclick={(e) => {
		(e.preventDefault(), onClick());
	}}
	class="btn-f w-10/12 rounded-lg bg-gradient-to-r from-indigo-2 via-indigo-1 to-indigo-2 py-3 text-center no-underline shadow-lg shadow-indigo-2/75"
	>{buttonText}</a
>

<style>
	.btn-f {
		border: none;
		text-decoration: none;
		color: white
	}
</style>
